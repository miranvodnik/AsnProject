//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule secondary-constraints
	//

	[DataContract]
	public class	secondary_constraints : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule secondary-constraints
		public enum production_kind : ushort	// enumerated production(s) of syntax rule secondary-constraints
		{
			g_secondary_constraints_1 = 1,	// secondary-constraints-body

			g_secondary_constraints_2 = 2,	// secondary-constraints ',' secondary-constraints-body Left

		};
		#endregion
		#region production markers associated with the syntax rule secondary-constraints

		// markers associated with production: secondary-constraints -> secondary-constraints-body

		public enum production_marker_1 : ushort
		{
			m_secondary_constraints_body,
			final
		};

		// markers associated with production: secondary-constraints -> secondary-constraints ',' secondary-constraints-body Left

		public enum production_marker_2 : ushort
		{
			m_secondary_constraints,
			m_secondary_constraints_body,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule secondary-constraints

		// Constructor declaration(s) associated with production(s) of syntax rule secondary-constraints

		//
		// Constructor associated with the following production(s)
		// secondary-constraints -> secondary-constraints-body

		//

		public secondary_constraints (secondary_constraints_body p_secondary_constraints_body) : base ((uint) ProductionID._secondary_constraints_ID, (uint) production_kind.g_secondary_constraints_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_secondary_constraints_body = p_secondary_constraints_body;
		}

		//
		// Constructor associated with the following production(s)
		// secondary-constraints -> secondary-constraints ',' secondary-constraints-body Left

		//

		public secondary_constraints (secondary_constraints p_secondary_constraints, SyntaxTreeToken p_token, secondary_constraints_body p_secondary_constraints_body) : base ((uint) ProductionID._secondary_constraints_ID, (uint) production_kind.g_secondary_constraints_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_secondary_constraints = p_secondary_constraints;
			children[1] = m_comma = p_token;
			children[2] = m_secondary_constraints_body = p_secondary_constraints_body;
		}

		public secondary_constraints () { }

		// Copy constructor

		public secondary_constraints (secondary_constraints p_secondary_constraints) : base (p_secondary_constraints.id, p_secondary_constraints.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_secondary_constraints.appInfo;
			switch ((production_kind) p_secondary_constraints.kind)
			{
				case production_kind.g_secondary_constraints_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_secondary_constraints_body = (p_secondary_constraints.m_secondary_constraints_body != null) ? new secondary_constraints_body (p_secondary_constraints.m_secondary_constraints_body) : null) != null) m_secondary_constraints_body.parent = this;
					break;
				case production_kind.g_secondary_constraints_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_secondary_constraints = (p_secondary_constraints.m_secondary_constraints != null) ? new secondary_constraints (p_secondary_constraints.m_secondary_constraints) : null) != null) m_secondary_constraints.parent = this;
					if ((children [1] = m_comma = (p_secondary_constraints.m_comma != null) ? new SyntaxTreeToken (p_secondary_constraints.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_secondary_constraints_body = (p_secondary_constraints.m_secondary_constraints_body != null) ? new secondary_constraints_body (p_secondary_constraints.m_secondary_constraints_body) : null) != null) m_secondary_constraints_body.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "secondary_constraints" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new secondary_constraints (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_secondary_constraints_body?.Dispose ();
				node.m_comma?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule secondary-constraints

		// Content changing function(s) associated with production(s) of syntax rule secondary-constraints

		//
		// Content changing function associated with following production(s)
		// secondary-constraints -> secondary-constraints-body

		//

		public void change(secondary_constraints_body p_secondary_constraints_body)
		{
			_init ();
			this.kind = (uint) production_kind.g_secondary_constraints_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_secondary_constraints_body = p_secondary_constraints_body;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// secondary-constraints -> secondary-constraints ',' secondary-constraints-body Left

		//

		public void change(secondary_constraints p_secondary_constraints, SyntaxTreeToken p_token, secondary_constraints_body p_secondary_constraints_body)
		{
			_init ();
			this.kind = (uint) production_kind.g_secondary_constraints_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_secondary_constraints = p_secondary_constraints;
			children [1] = m_comma = p_token;
			children [2] = m_secondary_constraints_body = p_secondary_constraints_body;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule secondary-constraints
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_secondary_constraints_body != null) && node.m_secondary_constraints_body.checkInclusion (element) ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule secondary-constraints

		//
		// emit production tree node associated with any production of syntax rule secondary-constraints
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_secondary_constraints_1:
						// emit syntax tree node associated with production
						// secondary-constraints: secondary-constraints-body

						s += " " + node.m_secondary_constraints_body.Emit (depth - 1);
						break;
					case production_kind.g_secondary_constraints_2:
						// emit syntax tree node associated with production
						// secondary-constraints: secondary-constraints ',' secondary-constraints-body Left

						s += " " + node.m_comma.Emit (depth - 1);
						s += " " + node.m_secondary_constraints_body.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule secondary-constraints
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "secondary_constraints (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_secondary_constraints_1:
						// emit syntax tree node associated with production
						// secondary-constraints: secondary-constraints-body

						str += node.m_secondary_constraints_body.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_secondary_constraints_2:
						// emit syntax tree node associated with production
						// secondary-constraints: secondary-constraints ',' secondary-constraints-body Left

						str += ' ';
						str += "comma";
						str += ' ';
						str += node.m_secondary_constraints_body.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule secondary-constraints

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule secondary-constraints with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					secondary_constraints.production_kind kind = (secondary_constraints.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case secondary_constraints.production_kind.g_secondary_constraints_1:
							// traverse syntax tree node associated with production
							// secondary-constraints: secondary-constraints-body

							node.m_secondary_constraints_body.Visit (visitor, appData);
							break;
						case secondary_constraints.production_kind.g_secondary_constraints_2:
							// traverse syntax tree node associated with production
							// secondary-constraints: secondary-constraints ',' secondary-constraints-body Left

							node.m_comma.Visit (visitor, appData);
							node.m_secondary_constraints_body.Visit (visitor, appData);
							break;
						}
					visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node, appData);
					return null;
				});
			visitor (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) this.kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			for (secondary_constraints node = this; node != null; node = node.m_secondary_constraints)
			{
				node.parent = parent;
				node.m_secondary_constraints_body?.reparent (parent);
				node.m_comma?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule secondary-constraints
		//

		public void _init ()
		{
			m_secondary_constraints_body = null;
			m_secondary_constraints = null;
			m_comma = null;
		}

		public delegate object IteratorDelegate (secondary_constraints p_secondary_constraints, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<secondary_constraints> stack = new Stack<secondary_constraints> ();
			secondary_constraints p_secondary_constraints;
			for (p_secondary_constraints = this; p_secondary_constraints != null; p_secondary_constraints = p_secondary_constraints.m_secondary_constraints)
				stack.Push (p_secondary_constraints);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule secondary-constraints

		// counter of all nodes associated with syntax rule secondary-constraints
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule secondary-constraints
		[DataMember (Name = "m_secondary_constraints_body")] public secondary_constraints_body m_secondary_constraints_body { get; private set; }
		[DataMember (Name = "m_secondary_constraints")] public secondary_constraints m_secondary_constraints { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule secondary-constraints

		// delegate function (callback) prototype associated with syntax rule secondary-constraints
		public delegate bool secondary_constraints_Callback (SyntaxTreeCallbackReason reason, secondary_constraints.production_kind kind, secondary_constraints p_secondary_constraints);

		// event associated with syntax rule secondary-constraints
		public event secondary_constraints_Callback secondary_constraints_Event;

		// event trigger associated with syntax rule secondary-constraints
		public bool Raise_secondary_constraints_Event (SyntaxTreeCallbackReason reason, secondary_constraints.production_kind kind, secondary_constraints p_secondary_constraints)
		{
			bool? status = secondary_constraints_Event?.Invoke (reason, kind, p_secondary_constraints);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule secondary-constraints
		//
		// traverse syntax tree node associated with any production of syntax rule secondary-constraints
		//

		public void Traverse (secondary_constraints p_secondary_constraints)
		{
			if (p_secondary_constraints.isLocked())
				return;
			if (Raise_secondary_constraints_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (secondary_constraints.production_kind) p_secondary_constraints.kind, p_secondary_constraints))
				p_secondary_constraints.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					secondary_constraints.production_kind kind = (secondary_constraints.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_secondary_constraints_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case secondary_constraints.production_kind.g_secondary_constraints_1:
								// traverse syntax tree node associated with production
								// secondary-constraints: secondary-constraints-body

								if (Raise_secondary_constraints_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_secondary_constraints_body);
								node.turn_inc ();
								Raise_secondary_constraints_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case secondary_constraints.production_kind.g_secondary_constraints_2:
								// traverse syntax tree node associated with production
								// secondary-constraints: secondary-constraints ',' secondary-constraints-body Left

								if (Raise_secondary_constraints_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_secondary_constraints_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_secondary_constraints_body);
								node.turn_inc ();
								Raise_secondary_constraints_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_secondary_constraints_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_secondary_constraints_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (secondary_constraints.production_kind) p_secondary_constraints.kind, p_secondary_constraints);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule secondary-constraints
		//

		public void TraverseCommon (secondary_constraints p_secondary_constraints)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_secondary_constraints.kind, p_secondary_constraints))
				p_secondary_constraints.Iterate (null, (node, appData) =>
				{
					secondary_constraints.production_kind kind = (secondary_constraints.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case secondary_constraints.production_kind.g_secondary_constraints_1:
							// traverse syntax tree node associated with production
							// secondary-constraints: secondary-constraints-body

							TraverseCommon (node.m_secondary_constraints_body);
							break;
						case secondary_constraints.production_kind.g_secondary_constraints_2:
							// traverse syntax tree node associated with production
							// secondary-constraints: secondary-constraints ',' secondary-constraints-body Left

							TraverseCommon (node.m_comma);
							TraverseCommon (node.m_secondary_constraints_body);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_secondary_constraints.kind, p_secondary_constraints);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule secondary-constraints

		//
		// create syntax tree node associated with production
		// secondary-constraints: secondary-constraints-body

		//

		public secondary_constraints secondary_constraints_1 (secondary_constraints_body p_secondary_constraints_body)
		{
			secondary_constraints p_secondary_constraints_ref = new secondary_constraints(p_secondary_constraints_body);
			p_secondary_constraints_body.parent = p_secondary_constraints_ref;
			Raise_secondary_constraints_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, secondary_constraints.production_kind.g_secondary_constraints_1, p_secondary_constraints_ref);
			return p_secondary_constraints_ref;
		}

		//
		// create syntax tree node associated with production
		// secondary-constraints: secondary-constraints ',' secondary-constraints-body Left

		//

		public secondary_constraints secondary_constraints_2 (secondary_constraints p_secondary_constraints, SyntaxTreeToken p_token, secondary_constraints_body p_secondary_constraints_body)
		{
			secondary_constraints p_secondary_constraints_ref = new secondary_constraints(p_secondary_constraints, p_token, p_secondary_constraints_body);
			p_secondary_constraints.parent = p_secondary_constraints_ref;
			p_token.parent = p_secondary_constraints_ref;
			p_secondary_constraints_body.parent = p_secondary_constraints_ref;
			Raise_secondary_constraints_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, secondary_constraints.production_kind.g_secondary_constraints_2, p_secondary_constraints_ref);
			return p_secondary_constraints_ref;
		}
		#endregion
	};
}
