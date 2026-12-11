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
	// class associated with syntax rule simple-name-set
	//

	[DataContract]
	public class	simple_name_set : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule simple-name-set
		public enum production_kind : ushort	// enumerated production(s) of syntax rule simple-name-set
		{
			g_simple_name_set_1 = 1,	// simple-name

			g_simple_name_set_2 = 2,	// simple-name-set '.' simple-name Left

		};
		#endregion
		#region production markers associated with the syntax rule simple-name-set

		// markers associated with production: simple-name-set -> simple-name

		public enum production_marker_1 : ushort
		{
			m_simple_name,
			final
		};

		// markers associated with production: simple-name-set -> simple-name-set '.' simple-name Left

		public enum production_marker_2 : ushort
		{
			m_simple_name_set,
			m_simple_name,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule simple-name-set

		// Constructor declaration(s) associated with production(s) of syntax rule simple-name-set

		//
		// Constructor associated with the following production(s)
		// simple-name-set -> simple-name

		//

		public simple_name_set (simple_name p_simple_name) : base ((uint) ProductionID._simple_name_set_ID, (uint) production_kind.g_simple_name_set_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_simple_name = p_simple_name;
		}

		//
		// Constructor associated with the following production(s)
		// simple-name-set -> simple-name-set '.' simple-name Left

		//

		public simple_name_set (simple_name_set p_simple_name_set, SyntaxTreeToken p_token, simple_name p_simple_name) : base ((uint) ProductionID._simple_name_set_ID, (uint) production_kind.g_simple_name_set_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_simple_name_set = p_simple_name_set;
			children[1] = m_dot = p_token;
			children[2] = m_simple_name = p_simple_name;
		}

		public simple_name_set () { }

		// Copy constructor

		public simple_name_set (simple_name_set p_simple_name_set) : base (p_simple_name_set.id, p_simple_name_set.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_simple_name_set.appInfo;
			switch ((production_kind) p_simple_name_set.kind)
			{
				case production_kind.g_simple_name_set_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_simple_name = (p_simple_name_set.m_simple_name != null) ? new simple_name (p_simple_name_set.m_simple_name) : null) != null) m_simple_name.parent = this;
					break;
				case production_kind.g_simple_name_set_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_simple_name_set = (p_simple_name_set.m_simple_name_set != null) ? new simple_name_set (p_simple_name_set.m_simple_name_set) : null) != null) m_simple_name_set.parent = this;
					if ((children [1] = m_dot = (p_simple_name_set.m_dot != null) ? new SyntaxTreeToken (p_simple_name_set.m_dot) : null) != null) m_dot.parent = this;
					if ((children [2] = m_simple_name = (p_simple_name_set.m_simple_name != null) ? new simple_name (p_simple_name_set.m_simple_name) : null) != null) m_simple_name.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "simple_name_set" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new simple_name_set (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_simple_name?.Dispose ();
				node.m_dot?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule simple-name-set

		// Content changing function(s) associated with production(s) of syntax rule simple-name-set

		//
		// Content changing function associated with following production(s)
		// simple-name-set -> simple-name

		//

		public void change(simple_name p_simple_name)
		{
			_init ();
			this.kind = (uint) production_kind.g_simple_name_set_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_simple_name = p_simple_name;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// simple-name-set -> simple-name-set '.' simple-name Left

		//

		public void change(simple_name_set p_simple_name_set, SyntaxTreeToken p_token, simple_name p_simple_name)
		{
			_init ();
			this.kind = (uint) production_kind.g_simple_name_set_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_simple_name_set = p_simple_name_set;
			children [1] = m_dot = p_token;
			children [2] = m_simple_name = p_simple_name;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule simple-name-set
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_simple_name != null) && node.m_simple_name.checkInclusion (element) ||
					(node.m_dot != null) && node.m_dot.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule simple-name-set

		//
		// emit production tree node associated with any production of syntax rule simple-name-set
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_simple_name_set_1:
						// emit syntax tree node associated with production
						// simple-name-set: simple-name

						s += " " + node.m_simple_name.Emit (depth - 1);
						break;
					case production_kind.g_simple_name_set_2:
						// emit syntax tree node associated with production
						// simple-name-set: simple-name-set '.' simple-name Left

						s += " " + node.m_dot.Emit (depth - 1);
						s += " " + node.m_simple_name.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule simple-name-set
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "simple_name_set (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_simple_name_set_1:
						// emit syntax tree node associated with production
						// simple-name-set: simple-name

						str += node.m_simple_name.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_simple_name_set_2:
						// emit syntax tree node associated with production
						// simple-name-set: simple-name-set '.' simple-name Left

						str += ' ';
						str += "dot";
						str += ' ';
						str += node.m_simple_name.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule simple-name-set

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule simple-name-set with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					simple_name_set.production_kind kind = (simple_name_set.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case simple_name_set.production_kind.g_simple_name_set_1:
							// traverse syntax tree node associated with production
							// simple-name-set: simple-name

							node.m_simple_name.Visit (visitor, appData);
							break;
						case simple_name_set.production_kind.g_simple_name_set_2:
							// traverse syntax tree node associated with production
							// simple-name-set: simple-name-set '.' simple-name Left

							node.m_dot.Visit (visitor, appData);
							node.m_simple_name.Visit (visitor, appData);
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
			for (simple_name_set node = this; node != null; node = node.m_simple_name_set)
			{
				node.parent = parent;
				node.m_simple_name?.reparent (parent);
				node.m_dot?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule simple-name-set
		//

		public void _init ()
		{
			m_simple_name = null;
			m_simple_name_set = null;
			m_dot = null;
		}

		public delegate object IteratorDelegate (simple_name_set p_simple_name_set, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<simple_name_set> stack = new Stack<simple_name_set> ();
			simple_name_set p_simple_name_set;
			for (p_simple_name_set = this; p_simple_name_set != null; p_simple_name_set = p_simple_name_set.m_simple_name_set)
				stack.Push (p_simple_name_set);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule simple-name-set

		// counter of all nodes associated with syntax rule simple-name-set
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule simple-name-set
		[DataMember (Name = "m_simple_name")] public simple_name m_simple_name { get; private set; }
		[DataMember (Name = "m_simple_name_set")] public simple_name_set m_simple_name_set { get; private set; }
		[DataMember (Name = "m_dot")] public SyntaxTreeToken m_dot { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule simple-name-set

		// delegate function (callback) prototype associated with syntax rule simple-name-set
		public delegate bool simple_name_set_Callback (SyntaxTreeCallbackReason reason, simple_name_set.production_kind kind, simple_name_set p_simple_name_set);

		// event associated with syntax rule simple-name-set
		public event simple_name_set_Callback simple_name_set_Event;

		// event trigger associated with syntax rule simple-name-set
		public bool Raise_simple_name_set_Event (SyntaxTreeCallbackReason reason, simple_name_set.production_kind kind, simple_name_set p_simple_name_set)
		{
			bool? status = simple_name_set_Event?.Invoke (reason, kind, p_simple_name_set);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule simple-name-set
		//
		// traverse syntax tree node associated with any production of syntax rule simple-name-set
		//

		public void Traverse (simple_name_set p_simple_name_set)
		{
			if (p_simple_name_set.isLocked())
				return;
			if (Raise_simple_name_set_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (simple_name_set.production_kind) p_simple_name_set.kind, p_simple_name_set))
				p_simple_name_set.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					simple_name_set.production_kind kind = (simple_name_set.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_simple_name_set_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case simple_name_set.production_kind.g_simple_name_set_1:
								// traverse syntax tree node associated with production
								// simple-name-set: simple-name

								if (Raise_simple_name_set_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_simple_name);
								node.turn_inc ();
								Raise_simple_name_set_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case simple_name_set.production_kind.g_simple_name_set_2:
								// traverse syntax tree node associated with production
								// simple-name-set: simple-name-set '.' simple-name Left

								if (Raise_simple_name_set_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_simple_name_set_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_simple_name);
								node.turn_inc ();
								Raise_simple_name_set_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_simple_name_set_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_simple_name_set_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (simple_name_set.production_kind) p_simple_name_set.kind, p_simple_name_set);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule simple-name-set
		//

		public void TraverseCommon (simple_name_set p_simple_name_set)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_simple_name_set.kind, p_simple_name_set))
				p_simple_name_set.Iterate (null, (node, appData) =>
				{
					simple_name_set.production_kind kind = (simple_name_set.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case simple_name_set.production_kind.g_simple_name_set_1:
							// traverse syntax tree node associated with production
							// simple-name-set: simple-name

							TraverseCommon (node.m_simple_name);
							break;
						case simple_name_set.production_kind.g_simple_name_set_2:
							// traverse syntax tree node associated with production
							// simple-name-set: simple-name-set '.' simple-name Left

							TraverseCommon (node.m_dot);
							TraverseCommon (node.m_simple_name);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_simple_name_set.kind, p_simple_name_set);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule simple-name-set

		//
		// create syntax tree node associated with production
		// simple-name-set: simple-name

		//

		public simple_name_set simple_name_set_1 (simple_name p_simple_name)
		{
			simple_name_set p_simple_name_set_ref = new simple_name_set(p_simple_name);
			p_simple_name.parent = p_simple_name_set_ref;
			Raise_simple_name_set_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, simple_name_set.production_kind.g_simple_name_set_1, p_simple_name_set_ref);
			return p_simple_name_set_ref;
		}

		//
		// create syntax tree node associated with production
		// simple-name-set: simple-name-set '.' simple-name Left

		//

		public simple_name_set simple_name_set_2 (simple_name_set p_simple_name_set, SyntaxTreeToken p_token, simple_name p_simple_name)
		{
			simple_name_set p_simple_name_set_ref = new simple_name_set(p_simple_name_set, p_token, p_simple_name);
			p_simple_name_set.parent = p_simple_name_set_ref;
			p_token.parent = p_simple_name_set_ref;
			p_simple_name.parent = p_simple_name_set_ref;
			Raise_simple_name_set_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, simple_name_set.production_kind.g_simple_name_set_2, p_simple_name_set_ref);
			return p_simple_name_set_ref;
		}
		#endregion
	};
}
