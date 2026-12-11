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
	// class associated with syntax rule statement-list
	//

	[DataContract]
	public class	statement_list : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule statement-list
		public enum production_kind : ushort	// enumerated production(s) of syntax rule statement-list
		{
			g_statement_list_1 = 1,	// statement

			g_statement_list_2 = 2,	// statement-list statement

		};
		#endregion
		#region production markers associated with the syntax rule statement-list

		// markers associated with production: statement-list -> statement

		public enum production_marker_1 : ushort
		{
			m_statement,
			final
		};

		// markers associated with production: statement-list -> statement-list statement

		public enum production_marker_2 : ushort
		{
			m_statement_list,
			m_statement,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule statement-list

		// Constructor declaration(s) associated with production(s) of syntax rule statement-list

		//
		// Constructor associated with the following production(s)
		// statement-list -> statement

		//

		public statement_list (statement p_statement) : base ((uint) ProductionID._statement_list_ID, (uint) production_kind.g_statement_list_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_statement = p_statement;
		}

		//
		// Constructor associated with the following production(s)
		// statement-list -> statement-list statement

		//

		public statement_list (statement_list p_statement_list, statement p_statement) : base ((uint) ProductionID._statement_list_ID, (uint) production_kind.g_statement_list_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_statement_list = p_statement_list;
			children[1] = m_statement = p_statement;
		}

		public statement_list () { }

		// Copy constructor

		public statement_list (statement_list p_statement_list) : base (p_statement_list.id, p_statement_list.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_statement_list.appInfo;
			switch ((production_kind) p_statement_list.kind)
			{
				case production_kind.g_statement_list_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_statement = (p_statement_list.m_statement != null) ? new statement (p_statement_list.m_statement) : null) != null) m_statement.parent = this;
					break;
				case production_kind.g_statement_list_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_statement_list = (p_statement_list.m_statement_list != null) ? new statement_list (p_statement_list.m_statement_list) : null) != null) m_statement_list.parent = this;
					if ((children [1] = m_statement = (p_statement_list.m_statement != null) ? new statement (p_statement_list.m_statement) : null) != null) m_statement.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "statement_list" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new statement_list (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_statement?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule statement-list

		// Content changing function(s) associated with production(s) of syntax rule statement-list

		//
		// Content changing function associated with following production(s)
		// statement-list -> statement

		//

		public void change(statement p_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_statement_list_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_statement = p_statement;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// statement-list -> statement-list statement

		//

		public void change(statement_list p_statement_list, statement p_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_statement_list_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_statement_list = p_statement_list;
			children [1] = m_statement = p_statement;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule statement-list
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_statement != null) && node.m_statement.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule statement-list

		//
		// emit production tree node associated with any production of syntax rule statement-list
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_statement_list_1:
						// emit syntax tree node associated with production
						// statement-list: statement

						s += " " + node.m_statement.Emit (depth - 1);
						break;
					case production_kind.g_statement_list_2:
						// emit syntax tree node associated with production
						// statement-list: statement-list statement

						s += " " + node.m_statement.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule statement-list
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "statement_list (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_statement_list_1:
						// emit syntax tree node associated with production
						// statement-list: statement

						str += node.m_statement.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_statement_list_2:
						// emit syntax tree node associated with production
						// statement-list: statement-list statement

						str += ' ';
						str += node.m_statement.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule statement-list

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule statement-list with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					statement_list.production_kind kind = (statement_list.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case statement_list.production_kind.g_statement_list_1:
							// traverse syntax tree node associated with production
							// statement-list: statement

							node.m_statement.Visit (visitor, appData);
							break;
						case statement_list.production_kind.g_statement_list_2:
							// traverse syntax tree node associated with production
							// statement-list: statement-list statement

							node.m_statement.Visit (visitor, appData);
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
			for (statement_list node = this; node != null; node = node.m_statement_list)
			{
				node.parent = parent;
				node.m_statement?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule statement-list
		//

		public void _init ()
		{
			m_statement = null;
			m_statement_list = null;
		}

		public delegate object IteratorDelegate (statement_list p_statement_list, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<statement_list> stack = new Stack<statement_list> ();
			statement_list p_statement_list;
			for (p_statement_list = this; p_statement_list != null; p_statement_list = p_statement_list.m_statement_list)
				stack.Push (p_statement_list);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule statement-list

		// counter of all nodes associated with syntax rule statement-list
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule statement-list
		[DataMember (Name = "m_statement")] public statement m_statement { get; private set; }
		[DataMember (Name = "m_statement_list")] public statement_list m_statement_list { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule statement-list

		// delegate function (callback) prototype associated with syntax rule statement-list
		public delegate bool statement_list_Callback (SyntaxTreeCallbackReason reason, statement_list.production_kind kind, statement_list p_statement_list);

		// event associated with syntax rule statement-list
		public event statement_list_Callback statement_list_Event;

		// event trigger associated with syntax rule statement-list
		public bool Raise_statement_list_Event (SyntaxTreeCallbackReason reason, statement_list.production_kind kind, statement_list p_statement_list)
		{
			bool? status = statement_list_Event?.Invoke (reason, kind, p_statement_list);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule statement-list
		//
		// traverse syntax tree node associated with any production of syntax rule statement-list
		//

		public void Traverse (statement_list p_statement_list)
		{
			if (p_statement_list.isLocked())
				return;
			if (Raise_statement_list_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (statement_list.production_kind) p_statement_list.kind, p_statement_list))
				p_statement_list.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					statement_list.production_kind kind = (statement_list.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_statement_list_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case statement_list.production_kind.g_statement_list_1:
								// traverse syntax tree node associated with production
								// statement-list: statement

								if (Raise_statement_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_statement);
								node.turn_inc ();
								Raise_statement_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case statement_list.production_kind.g_statement_list_2:
								// traverse syntax tree node associated with production
								// statement-list: statement-list statement

								if (Raise_statement_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_statement_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_statement);
								node.turn_inc ();
								Raise_statement_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_statement_list_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_statement_list_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (statement_list.production_kind) p_statement_list.kind, p_statement_list);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule statement-list
		//

		public void TraverseCommon (statement_list p_statement_list)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_statement_list.kind, p_statement_list))
				p_statement_list.Iterate (null, (node, appData) =>
				{
					statement_list.production_kind kind = (statement_list.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case statement_list.production_kind.g_statement_list_1:
							// traverse syntax tree node associated with production
							// statement-list: statement

							TraverseCommon (node.m_statement);
							break;
						case statement_list.production_kind.g_statement_list_2:
							// traverse syntax tree node associated with production
							// statement-list: statement-list statement

							TraverseCommon (node.m_statement);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_statement_list.kind, p_statement_list);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule statement-list

		//
		// create syntax tree node associated with production
		// statement-list: statement

		//

		public statement_list statement_list_1 (statement p_statement)
		{
			statement_list p_statement_list_ref = new statement_list(p_statement);
			p_statement.parent = p_statement_list_ref;
			Raise_statement_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, statement_list.production_kind.g_statement_list_1, p_statement_list_ref);
			return p_statement_list_ref;
		}

		//
		// create syntax tree node associated with production
		// statement-list: statement-list statement

		//

		public statement_list statement_list_2 (statement_list p_statement_list, statement p_statement)
		{
			statement_list p_statement_list_ref = new statement_list(p_statement_list, p_statement);
			p_statement_list.parent = p_statement_list_ref;
			p_statement.parent = p_statement_list_ref;
			Raise_statement_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, statement_list.production_kind.g_statement_list_2, p_statement_list_ref);
			return p_statement_list_ref;
		}
		#endregion
	};
}
