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
	// class associated with syntax rule dependent-access-list
	//

	[DataContract]
	public class	dependent_access_list : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule dependent-access-list
		public enum production_kind : ushort	// enumerated production(s) of syntax rule dependent-access-list
		{
			g_dependent_access_list_1 = 1,	// dependent-access

			g_dependent_access_list_2 = 2,	// dependent-access-list dependent-access

		};
		#endregion
		#region production markers associated with the syntax rule dependent-access-list

		// markers associated with production: dependent-access-list -> dependent-access

		public enum production_marker_1 : ushort
		{
			m_dependent_access,
			final
		};

		// markers associated with production: dependent-access-list -> dependent-access-list dependent-access

		public enum production_marker_2 : ushort
		{
			m_dependent_access_list,
			m_dependent_access,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule dependent-access-list

		// Constructor declaration(s) associated with production(s) of syntax rule dependent-access-list

		//
		// Constructor associated with the following production(s)
		// dependent-access-list -> dependent-access

		//

		public dependent_access_list (dependent_access p_dependent_access) : base ((uint) ProductionID._dependent_access_list_ID, (uint) production_kind.g_dependent_access_list_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_dependent_access = p_dependent_access;
		}

		//
		// Constructor associated with the following production(s)
		// dependent-access-list -> dependent-access-list dependent-access

		//

		public dependent_access_list (dependent_access_list p_dependent_access_list, dependent_access p_dependent_access) : base ((uint) ProductionID._dependent_access_list_ID, (uint) production_kind.g_dependent_access_list_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_dependent_access_list = p_dependent_access_list;
			children[1] = m_dependent_access = p_dependent_access;
		}

		public dependent_access_list () { }

		// Copy constructor

		public dependent_access_list (dependent_access_list p_dependent_access_list) : base (p_dependent_access_list.id, p_dependent_access_list.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_dependent_access_list.appInfo;
			switch ((production_kind) p_dependent_access_list.kind)
			{
				case production_kind.g_dependent_access_list_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_dependent_access = (p_dependent_access_list.m_dependent_access != null) ? new dependent_access (p_dependent_access_list.m_dependent_access) : null) != null) m_dependent_access.parent = this;
					break;
				case production_kind.g_dependent_access_list_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_dependent_access_list = (p_dependent_access_list.m_dependent_access_list != null) ? new dependent_access_list (p_dependent_access_list.m_dependent_access_list) : null) != null) m_dependent_access_list.parent = this;
					if ((children [1] = m_dependent_access = (p_dependent_access_list.m_dependent_access != null) ? new dependent_access (p_dependent_access_list.m_dependent_access) : null) != null) m_dependent_access.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "dependent_access_list" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new dependent_access_list (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_dependent_access?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule dependent-access-list

		// Content changing function(s) associated with production(s) of syntax rule dependent-access-list

		//
		// Content changing function associated with following production(s)
		// dependent-access-list -> dependent-access

		//

		public void change(dependent_access p_dependent_access)
		{
			_init ();
			this.kind = (uint) production_kind.g_dependent_access_list_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_dependent_access = p_dependent_access;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// dependent-access-list -> dependent-access-list dependent-access

		//

		public void change(dependent_access_list p_dependent_access_list, dependent_access p_dependent_access)
		{
			_init ();
			this.kind = (uint) production_kind.g_dependent_access_list_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_dependent_access_list = p_dependent_access_list;
			children [1] = m_dependent_access = p_dependent_access;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule dependent-access-list
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_dependent_access != null) && node.m_dependent_access.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule dependent-access-list

		//
		// emit production tree node associated with any production of syntax rule dependent-access-list
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_dependent_access_list_1:
						// emit syntax tree node associated with production
						// dependent-access-list: dependent-access

						s += " " + node.m_dependent_access.Emit (depth - 1);
						break;
					case production_kind.g_dependent_access_list_2:
						// emit syntax tree node associated with production
						// dependent-access-list: dependent-access-list dependent-access

						s += " " + node.m_dependent_access.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule dependent-access-list
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "dependent_access_list (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_dependent_access_list_1:
						// emit syntax tree node associated with production
						// dependent-access-list: dependent-access

						str += node.m_dependent_access.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_dependent_access_list_2:
						// emit syntax tree node associated with production
						// dependent-access-list: dependent-access-list dependent-access

						str += ' ';
						str += node.m_dependent_access.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule dependent-access-list

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule dependent-access-list with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					dependent_access_list.production_kind kind = (dependent_access_list.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case dependent_access_list.production_kind.g_dependent_access_list_1:
							// traverse syntax tree node associated with production
							// dependent-access-list: dependent-access

							node.m_dependent_access.Visit (visitor, appData);
							break;
						case dependent_access_list.production_kind.g_dependent_access_list_2:
							// traverse syntax tree node associated with production
							// dependent-access-list: dependent-access-list dependent-access

							node.m_dependent_access.Visit (visitor, appData);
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
			for (dependent_access_list node = this; node != null; node = node.m_dependent_access_list)
			{
				node.parent = parent;
				node.m_dependent_access?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule dependent-access-list
		//

		public void _init ()
		{
			m_dependent_access = null;
			m_dependent_access_list = null;
		}

		public delegate object IteratorDelegate (dependent_access_list p_dependent_access_list, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<dependent_access_list> stack = new Stack<dependent_access_list> ();
			dependent_access_list p_dependent_access_list;
			for (p_dependent_access_list = this; p_dependent_access_list != null; p_dependent_access_list = p_dependent_access_list.m_dependent_access_list)
				stack.Push (p_dependent_access_list);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule dependent-access-list

		// counter of all nodes associated with syntax rule dependent-access-list
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule dependent-access-list
		[DataMember (Name = "m_dependent_access")] public dependent_access m_dependent_access { get; private set; }
		[DataMember (Name = "m_dependent_access_list")] public dependent_access_list m_dependent_access_list { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule dependent-access-list

		// delegate function (callback) prototype associated with syntax rule dependent-access-list
		public delegate bool dependent_access_list_Callback (SyntaxTreeCallbackReason reason, dependent_access_list.production_kind kind, dependent_access_list p_dependent_access_list);

		// event associated with syntax rule dependent-access-list
		public event dependent_access_list_Callback dependent_access_list_Event;

		// event trigger associated with syntax rule dependent-access-list
		public bool Raise_dependent_access_list_Event (SyntaxTreeCallbackReason reason, dependent_access_list.production_kind kind, dependent_access_list p_dependent_access_list)
		{
			bool? status = dependent_access_list_Event?.Invoke (reason, kind, p_dependent_access_list);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule dependent-access-list
		//
		// traverse syntax tree node associated with any production of syntax rule dependent-access-list
		//

		public void Traverse (dependent_access_list p_dependent_access_list)
		{
			if (p_dependent_access_list.isLocked())
				return;
			if (Raise_dependent_access_list_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (dependent_access_list.production_kind) p_dependent_access_list.kind, p_dependent_access_list))
				p_dependent_access_list.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					dependent_access_list.production_kind kind = (dependent_access_list.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_dependent_access_list_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case dependent_access_list.production_kind.g_dependent_access_list_1:
								// traverse syntax tree node associated with production
								// dependent-access-list: dependent-access

								if (Raise_dependent_access_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_dependent_access);
								node.turn_inc ();
								Raise_dependent_access_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case dependent_access_list.production_kind.g_dependent_access_list_2:
								// traverse syntax tree node associated with production
								// dependent-access-list: dependent-access-list dependent-access

								if (Raise_dependent_access_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_dependent_access_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_dependent_access);
								node.turn_inc ();
								Raise_dependent_access_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_dependent_access_list_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_dependent_access_list_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (dependent_access_list.production_kind) p_dependent_access_list.kind, p_dependent_access_list);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule dependent-access-list
		//

		public void TraverseCommon (dependent_access_list p_dependent_access_list)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_dependent_access_list.kind, p_dependent_access_list))
				p_dependent_access_list.Iterate (null, (node, appData) =>
				{
					dependent_access_list.production_kind kind = (dependent_access_list.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case dependent_access_list.production_kind.g_dependent_access_list_1:
							// traverse syntax tree node associated with production
							// dependent-access-list: dependent-access

							TraverseCommon (node.m_dependent_access);
							break;
						case dependent_access_list.production_kind.g_dependent_access_list_2:
							// traverse syntax tree node associated with production
							// dependent-access-list: dependent-access-list dependent-access

							TraverseCommon (node.m_dependent_access);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_dependent_access_list.kind, p_dependent_access_list);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule dependent-access-list

		//
		// create syntax tree node associated with production
		// dependent-access-list: dependent-access

		//

		public dependent_access_list dependent_access_list_1 (dependent_access p_dependent_access)
		{
			dependent_access_list p_dependent_access_list_ref = new dependent_access_list(p_dependent_access);
			p_dependent_access.parent = p_dependent_access_list_ref;
			Raise_dependent_access_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, dependent_access_list.production_kind.g_dependent_access_list_1, p_dependent_access_list_ref);
			return p_dependent_access_list_ref;
		}

		//
		// create syntax tree node associated with production
		// dependent-access-list: dependent-access-list dependent-access

		//

		public dependent_access_list dependent_access_list_2 (dependent_access_list p_dependent_access_list, dependent_access p_dependent_access)
		{
			dependent_access_list p_dependent_access_list_ref = new dependent_access_list(p_dependent_access_list, p_dependent_access);
			p_dependent_access_list.parent = p_dependent_access_list_ref;
			p_dependent_access.parent = p_dependent_access_list_ref;
			Raise_dependent_access_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, dependent_access_list.production_kind.g_dependent_access_list_2, p_dependent_access_list_ref);
			return p_dependent_access_list_ref;
		}
		#endregion
	};
}
