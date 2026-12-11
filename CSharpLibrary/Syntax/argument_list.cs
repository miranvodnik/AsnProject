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
	// class associated with syntax rule argument-list
	//

	[DataContract]
	public class	argument_list : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule argument-list
		public enum production_kind : ushort	// enumerated production(s) of syntax rule argument-list
		{
			g_argument_list_1 = 1,	// argument

			g_argument_list_2 = 2,	// argument-list ',' argument Left

		};
		#endregion
		#region production markers associated with the syntax rule argument-list

		// markers associated with production: argument-list -> argument

		public enum production_marker_1 : ushort
		{
			m_argument,
			final
		};

		// markers associated with production: argument-list -> argument-list ',' argument Left

		public enum production_marker_2 : ushort
		{
			m_argument_list,
			m_argument,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule argument-list

		// Constructor declaration(s) associated with production(s) of syntax rule argument-list

		//
		// Constructor associated with the following production(s)
		// argument-list -> argument

		//

		public argument_list (argument p_argument) : base ((uint) ProductionID._argument_list_ID, (uint) production_kind.g_argument_list_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_argument = p_argument;
		}

		//
		// Constructor associated with the following production(s)
		// argument-list -> argument-list ',' argument Left

		//

		public argument_list (argument_list p_argument_list, SyntaxTreeToken p_token, argument p_argument) : base ((uint) ProductionID._argument_list_ID, (uint) production_kind.g_argument_list_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_argument_list = p_argument_list;
			children[1] = m_comma = p_token;
			children[2] = m_argument = p_argument;
		}

		public argument_list () { }

		// Copy constructor

		public argument_list (argument_list p_argument_list) : base (p_argument_list.id, p_argument_list.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_argument_list.appInfo;
			switch ((production_kind) p_argument_list.kind)
			{
				case production_kind.g_argument_list_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_argument = (p_argument_list.m_argument != null) ? new argument (p_argument_list.m_argument) : null) != null) m_argument.parent = this;
					break;
				case production_kind.g_argument_list_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_argument_list = (p_argument_list.m_argument_list != null) ? new argument_list (p_argument_list.m_argument_list) : null) != null) m_argument_list.parent = this;
					if ((children [1] = m_comma = (p_argument_list.m_comma != null) ? new SyntaxTreeToken (p_argument_list.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_argument = (p_argument_list.m_argument != null) ? new argument (p_argument_list.m_argument) : null) != null) m_argument.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "argument_list" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new argument_list (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_argument?.Dispose ();
				node.m_comma?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule argument-list

		// Content changing function(s) associated with production(s) of syntax rule argument-list

		//
		// Content changing function associated with following production(s)
		// argument-list -> argument

		//

		public void change(argument p_argument)
		{
			_init ();
			this.kind = (uint) production_kind.g_argument_list_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_argument = p_argument;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// argument-list -> argument-list ',' argument Left

		//

		public void change(argument_list p_argument_list, SyntaxTreeToken p_token, argument p_argument)
		{
			_init ();
			this.kind = (uint) production_kind.g_argument_list_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_argument_list = p_argument_list;
			children [1] = m_comma = p_token;
			children [2] = m_argument = p_argument;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule argument-list
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_argument != null) && node.m_argument.checkInclusion (element) ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule argument-list

		//
		// emit production tree node associated with any production of syntax rule argument-list
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_argument_list_1:
						// emit syntax tree node associated with production
						// argument-list: argument

						s += " " + node.m_argument.Emit (depth - 1);
						break;
					case production_kind.g_argument_list_2:
						// emit syntax tree node associated with production
						// argument-list: argument-list ',' argument Left

						s += " " + node.m_comma.Emit (depth - 1);
						s += " " + node.m_argument.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule argument-list
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "argument_list (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_argument_list_1:
						// emit syntax tree node associated with production
						// argument-list: argument

						str += node.m_argument.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_argument_list_2:
						// emit syntax tree node associated with production
						// argument-list: argument-list ',' argument Left

						str += ' ';
						str += "comma";
						str += ' ';
						str += node.m_argument.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule argument-list

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule argument-list with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					argument_list.production_kind kind = (argument_list.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case argument_list.production_kind.g_argument_list_1:
							// traverse syntax tree node associated with production
							// argument-list: argument

							node.m_argument.Visit (visitor, appData);
							break;
						case argument_list.production_kind.g_argument_list_2:
							// traverse syntax tree node associated with production
							// argument-list: argument-list ',' argument Left

							node.m_comma.Visit (visitor, appData);
							node.m_argument.Visit (visitor, appData);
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
			for (argument_list node = this; node != null; node = node.m_argument_list)
			{
				node.parent = parent;
				node.m_argument?.reparent (parent);
				node.m_comma?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule argument-list
		//

		public void _init ()
		{
			m_argument = null;
			m_argument_list = null;
			m_comma = null;
		}

		public delegate object IteratorDelegate (argument_list p_argument_list, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<argument_list> stack = new Stack<argument_list> ();
			argument_list p_argument_list;
			for (p_argument_list = this; p_argument_list != null; p_argument_list = p_argument_list.m_argument_list)
				stack.Push (p_argument_list);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule argument-list

		// counter of all nodes associated with syntax rule argument-list
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule argument-list
		[DataMember (Name = "m_argument")] public argument m_argument { get; private set; }
		[DataMember (Name = "m_argument_list")] public argument_list m_argument_list { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule argument-list

		// delegate function (callback) prototype associated with syntax rule argument-list
		public delegate bool argument_list_Callback (SyntaxTreeCallbackReason reason, argument_list.production_kind kind, argument_list p_argument_list);

		// event associated with syntax rule argument-list
		public event argument_list_Callback argument_list_Event;

		// event trigger associated with syntax rule argument-list
		public bool Raise_argument_list_Event (SyntaxTreeCallbackReason reason, argument_list.production_kind kind, argument_list p_argument_list)
		{
			bool? status = argument_list_Event?.Invoke (reason, kind, p_argument_list);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule argument-list
		//
		// traverse syntax tree node associated with any production of syntax rule argument-list
		//

		public void Traverse (argument_list p_argument_list)
		{
			if (p_argument_list.isLocked())
				return;
			if (Raise_argument_list_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (argument_list.production_kind) p_argument_list.kind, p_argument_list))
				p_argument_list.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					argument_list.production_kind kind = (argument_list.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_argument_list_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case argument_list.production_kind.g_argument_list_1:
								// traverse syntax tree node associated with production
								// argument-list: argument

								if (Raise_argument_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_argument);
								node.turn_inc ();
								Raise_argument_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case argument_list.production_kind.g_argument_list_2:
								// traverse syntax tree node associated with production
								// argument-list: argument-list ',' argument Left

								if (Raise_argument_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_argument_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_argument);
								node.turn_inc ();
								Raise_argument_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_argument_list_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_argument_list_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (argument_list.production_kind) p_argument_list.kind, p_argument_list);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule argument-list
		//

		public void TraverseCommon (argument_list p_argument_list)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_argument_list.kind, p_argument_list))
				p_argument_list.Iterate (null, (node, appData) =>
				{
					argument_list.production_kind kind = (argument_list.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case argument_list.production_kind.g_argument_list_1:
							// traverse syntax tree node associated with production
							// argument-list: argument

							TraverseCommon (node.m_argument);
							break;
						case argument_list.production_kind.g_argument_list_2:
							// traverse syntax tree node associated with production
							// argument-list: argument-list ',' argument Left

							TraverseCommon (node.m_comma);
							TraverseCommon (node.m_argument);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_argument_list.kind, p_argument_list);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule argument-list

		//
		// create syntax tree node associated with production
		// argument-list: argument

		//

		public argument_list argument_list_1 (argument p_argument)
		{
			argument_list p_argument_list_ref = new argument_list(p_argument);
			p_argument.parent = p_argument_list_ref;
			Raise_argument_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, argument_list.production_kind.g_argument_list_1, p_argument_list_ref);
			return p_argument_list_ref;
		}

		//
		// create syntax tree node associated with production
		// argument-list: argument-list ',' argument Left

		//

		public argument_list argument_list_2 (argument_list p_argument_list, SyntaxTreeToken p_token, argument p_argument)
		{
			argument_list p_argument_list_ref = new argument_list(p_argument_list, p_token, p_argument);
			p_argument_list.parent = p_argument_list_ref;
			p_token.parent = p_argument_list_ref;
			p_argument.parent = p_argument_list_ref;
			Raise_argument_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, argument_list.production_kind.g_argument_list_2, p_argument_list_ref);
			return p_argument_list_ref;
		}
		#endregion
	};
}
