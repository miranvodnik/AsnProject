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
	// class associated with syntax rule dim-separators
	//

	[DataContract]
	public class	dim_separators : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule dim-separators
		public enum production_kind : ushort	// enumerated production(s) of syntax rule dim-separators
		{
			g_dim_separators_1 = 1,	// ','

			g_dim_separators_2 = 2,	// dim-separators ','

		};
		#endregion
		#region production markers associated with the syntax rule dim-separators

		// markers associated with production: dim-separators -> ','

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: dim-separators -> dim-separators ','

		public enum production_marker_2 : ushort
		{
			m_dim_separators,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule dim-separators

		// Constructor declaration(s) associated with production(s) of syntax rule dim-separators

		//
		// Constructor associated with the following production(s)
		// dim-separators -> ','

		//

		public dim_separators (SyntaxTreeToken p_token) : base ((uint) ProductionID._dim_separators_ID, (uint) production_kind.g_dim_separators_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_comma = p_token;
		}

		//
		// Constructor associated with the following production(s)
		// dim-separators -> dim-separators ','

		//

		public dim_separators (dim_separators p_dim_separators, SyntaxTreeToken p_token) : base ((uint) ProductionID._dim_separators_ID, (uint) production_kind.g_dim_separators_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_dim_separators = p_dim_separators;
			children[1] = m_comma = p_token;
		}

		public dim_separators () { }

		// Copy constructor

		public dim_separators (dim_separators p_dim_separators) : base (p_dim_separators.id, p_dim_separators.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_dim_separators.appInfo;
			switch ((production_kind) p_dim_separators.kind)
			{
				case production_kind.g_dim_separators_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_comma = (p_dim_separators.m_comma != null) ? new SyntaxTreeToken (p_dim_separators.m_comma) : null) != null) m_comma.parent = this;
					break;
				case production_kind.g_dim_separators_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_dim_separators = (p_dim_separators.m_dim_separators != null) ? new dim_separators (p_dim_separators.m_dim_separators) : null) != null) m_dim_separators.parent = this;
					if ((children [1] = m_comma = (p_dim_separators.m_comma != null) ? new SyntaxTreeToken (p_dim_separators.m_comma) : null) != null) m_comma.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "dim_separators" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new dim_separators (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_comma?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule dim-separators

		// Content changing function(s) associated with production(s) of syntax rule dim-separators

		//
		// Content changing function associated with following production(s)
		// dim-separators -> ','

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_dim_separators_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_comma = p_token;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// dim-separators -> dim-separators ','

		//

		public void change(dim_separators p_dim_separators, SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_dim_separators_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_dim_separators = p_dim_separators;
			children [1] = m_comma = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule dim-separators
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule dim-separators

		//
		// emit production tree node associated with any production of syntax rule dim-separators
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_dim_separators_1:
						// emit syntax tree node associated with production
						// dim-separators: ','

						s += " " + node.m_comma.Emit (depth - 1);
						break;
					case production_kind.g_dim_separators_2:
						// emit syntax tree node associated with production
						// dim-separators: dim-separators ','

						s += " " + node.m_comma.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule dim-separators
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "dim_separators (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_dim_separators_1:
						// emit syntax tree node associated with production
						// dim-separators: ','

						str += "comma";
						break;
					case production_kind.g_dim_separators_2:
						// emit syntax tree node associated with production
						// dim-separators: dim-separators ','

						str += ' ';
						str += "comma";
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule dim-separators

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule dim-separators with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					dim_separators.production_kind kind = (dim_separators.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case dim_separators.production_kind.g_dim_separators_1:
							// traverse syntax tree node associated with production
							// dim-separators: ','

							node.m_comma.Visit (visitor, appData);
							break;
						case dim_separators.production_kind.g_dim_separators_2:
							// traverse syntax tree node associated with production
							// dim-separators: dim-separators ','

							node.m_comma.Visit (visitor, appData);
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
			for (dim_separators node = this; node != null; node = node.m_dim_separators)
			{
				node.parent = parent;
				node.m_comma?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule dim-separators
		//

		public void _init ()
		{
			m_comma = null;
			m_dim_separators = null;
		}

		public delegate object IteratorDelegate (dim_separators p_dim_separators, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<dim_separators> stack = new Stack<dim_separators> ();
			dim_separators p_dim_separators;
			for (p_dim_separators = this; p_dim_separators != null; p_dim_separators = p_dim_separators.m_dim_separators)
				stack.Push (p_dim_separators);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule dim-separators

		// counter of all nodes associated with syntax rule dim-separators
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule dim-separators
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		[DataMember (Name = "m_dim_separators")] public dim_separators m_dim_separators { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule dim-separators

		// delegate function (callback) prototype associated with syntax rule dim-separators
		public delegate bool dim_separators_Callback (SyntaxTreeCallbackReason reason, dim_separators.production_kind kind, dim_separators p_dim_separators);

		// event associated with syntax rule dim-separators
		public event dim_separators_Callback dim_separators_Event;

		// event trigger associated with syntax rule dim-separators
		public bool Raise_dim_separators_Event (SyntaxTreeCallbackReason reason, dim_separators.production_kind kind, dim_separators p_dim_separators)
		{
			bool? status = dim_separators_Event?.Invoke (reason, kind, p_dim_separators);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule dim-separators
		//
		// traverse syntax tree node associated with any production of syntax rule dim-separators
		//

		public void Traverse (dim_separators p_dim_separators)
		{
			if (p_dim_separators.isLocked())
				return;
			if (Raise_dim_separators_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (dim_separators.production_kind) p_dim_separators.kind, p_dim_separators))
				p_dim_separators.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					dim_separators.production_kind kind = (dim_separators.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_dim_separators_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case dim_separators.production_kind.g_dim_separators_1:
								// traverse syntax tree node associated with production
								// dim-separators: ','

							break;
							case dim_separators.production_kind.g_dim_separators_2:
								// traverse syntax tree node associated with production
								// dim-separators: dim-separators ','

								if (Raise_dim_separators_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								Raise_dim_separators_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_dim_separators_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_dim_separators_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (dim_separators.production_kind) p_dim_separators.kind, p_dim_separators);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule dim-separators
		//

		public void TraverseCommon (dim_separators p_dim_separators)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_dim_separators.kind, p_dim_separators))
				p_dim_separators.Iterate (null, (node, appData) =>
				{
					dim_separators.production_kind kind = (dim_separators.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case dim_separators.production_kind.g_dim_separators_1:
							// traverse syntax tree node associated with production
							// dim-separators: ','

							TraverseCommon (node.m_comma);
							break;
						case dim_separators.production_kind.g_dim_separators_2:
							// traverse syntax tree node associated with production
							// dim-separators: dim-separators ','

							TraverseCommon (node.m_comma);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_dim_separators.kind, p_dim_separators);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule dim-separators

		//
		// create syntax tree node associated with production
		// dim-separators: ','

		//

		public dim_separators dim_separators_1 (SyntaxTreeToken p_token)
		{
			dim_separators p_dim_separators_ref = new dim_separators(p_token);
			p_token.parent = p_dim_separators_ref;
			Raise_dim_separators_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, dim_separators.production_kind.g_dim_separators_1, p_dim_separators_ref);
			return p_dim_separators_ref;
		}

		//
		// create syntax tree node associated with production
		// dim-separators: dim-separators ','

		//

		public dim_separators dim_separators_2 (dim_separators p_dim_separators, SyntaxTreeToken p_token)
		{
			dim_separators p_dim_separators_ref = new dim_separators(p_dim_separators, p_token);
			p_dim_separators.parent = p_dim_separators_ref;
			p_token.parent = p_dim_separators_ref;
			Raise_dim_separators_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, dim_separators.production_kind.g_dim_separators_2, p_dim_separators_ref);
			return p_dim_separators_ref;
		}
		#endregion
	};
}
