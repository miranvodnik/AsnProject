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
	// class associated with syntax rule named-argument-list
	//

	[DataContract]
	public class	named_argument_list : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule named-argument-list
		public enum production_kind : ushort	// enumerated production(s) of syntax rule named-argument-list
		{
			g_named_argument_list_1 = 1,	// named-argument

			g_named_argument_list_2 = 2,	// named-argument-list ',' named-argument Left

		};
		#endregion
		#region production markers associated with the syntax rule named-argument-list

		// markers associated with production: named-argument-list -> named-argument

		public enum production_marker_1 : ushort
		{
			m_named_argument,
			final
		};

		// markers associated with production: named-argument-list -> named-argument-list ',' named-argument Left

		public enum production_marker_2 : ushort
		{
			m_named_argument_list,
			m_named_argument,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule named-argument-list

		// Constructor declaration(s) associated with production(s) of syntax rule named-argument-list

		//
		// Constructor associated with the following production(s)
		// named-argument-list -> named-argument

		//

		public named_argument_list (named_argument p_named_argument) : base ((uint) ProductionID._named_argument_list_ID, (uint) production_kind.g_named_argument_list_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_named_argument = p_named_argument;
		}

		//
		// Constructor associated with the following production(s)
		// named-argument-list -> named-argument-list ',' named-argument Left

		//

		public named_argument_list (named_argument_list p_named_argument_list, SyntaxTreeToken p_token, named_argument p_named_argument) : base ((uint) ProductionID._named_argument_list_ID, (uint) production_kind.g_named_argument_list_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_named_argument_list = p_named_argument_list;
			children[1] = m_comma = p_token;
			children[2] = m_named_argument = p_named_argument;
		}

		public named_argument_list () { }

		// Copy constructor

		public named_argument_list (named_argument_list p_named_argument_list) : base (p_named_argument_list.id, p_named_argument_list.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_named_argument_list.appInfo;
			switch ((production_kind) p_named_argument_list.kind)
			{
				case production_kind.g_named_argument_list_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_named_argument = (p_named_argument_list.m_named_argument != null) ? new named_argument (p_named_argument_list.m_named_argument) : null) != null) m_named_argument.parent = this;
					break;
				case production_kind.g_named_argument_list_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_named_argument_list = (p_named_argument_list.m_named_argument_list != null) ? new named_argument_list (p_named_argument_list.m_named_argument_list) : null) != null) m_named_argument_list.parent = this;
					if ((children [1] = m_comma = (p_named_argument_list.m_comma != null) ? new SyntaxTreeToken (p_named_argument_list.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_named_argument = (p_named_argument_list.m_named_argument != null) ? new named_argument (p_named_argument_list.m_named_argument) : null) != null) m_named_argument.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "named_argument_list" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new named_argument_list (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_named_argument?.Dispose ();
				node.m_comma?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule named-argument-list

		// Content changing function(s) associated with production(s) of syntax rule named-argument-list

		//
		// Content changing function associated with following production(s)
		// named-argument-list -> named-argument

		//

		public void change(named_argument p_named_argument)
		{
			_init ();
			this.kind = (uint) production_kind.g_named_argument_list_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_named_argument = p_named_argument;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// named-argument-list -> named-argument-list ',' named-argument Left

		//

		public void change(named_argument_list p_named_argument_list, SyntaxTreeToken p_token, named_argument p_named_argument)
		{
			_init ();
			this.kind = (uint) production_kind.g_named_argument_list_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_named_argument_list = p_named_argument_list;
			children [1] = m_comma = p_token;
			children [2] = m_named_argument = p_named_argument;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule named-argument-list
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_named_argument != null) && node.m_named_argument.checkInclusion (element) ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule named-argument-list

		//
		// emit production tree node associated with any production of syntax rule named-argument-list
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_named_argument_list_1:
						// emit syntax tree node associated with production
						// named-argument-list: named-argument

						s += " " + node.m_named_argument.Emit (depth - 1);
						break;
					case production_kind.g_named_argument_list_2:
						// emit syntax tree node associated with production
						// named-argument-list: named-argument-list ',' named-argument Left

						s += " " + node.m_comma.Emit (depth - 1);
						s += " " + node.m_named_argument.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule named-argument-list
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "named_argument_list (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_named_argument_list_1:
						// emit syntax tree node associated with production
						// named-argument-list: named-argument

						str += node.m_named_argument.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_named_argument_list_2:
						// emit syntax tree node associated with production
						// named-argument-list: named-argument-list ',' named-argument Left

						str += ' ';
						str += "comma";
						str += ' ';
						str += node.m_named_argument.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule named-argument-list

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule named-argument-list with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					named_argument_list.production_kind kind = (named_argument_list.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case named_argument_list.production_kind.g_named_argument_list_1:
							// traverse syntax tree node associated with production
							// named-argument-list: named-argument

							node.m_named_argument.Visit (visitor, appData);
							break;
						case named_argument_list.production_kind.g_named_argument_list_2:
							// traverse syntax tree node associated with production
							// named-argument-list: named-argument-list ',' named-argument Left

							node.m_comma.Visit (visitor, appData);
							node.m_named_argument.Visit (visitor, appData);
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
			for (named_argument_list node = this; node != null; node = node.m_named_argument_list)
			{
				node.parent = parent;
				node.m_named_argument?.reparent (parent);
				node.m_comma?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule named-argument-list
		//

		public void _init ()
		{
			m_named_argument = null;
			m_named_argument_list = null;
			m_comma = null;
		}

		public delegate object IteratorDelegate (named_argument_list p_named_argument_list, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<named_argument_list> stack = new Stack<named_argument_list> ();
			named_argument_list p_named_argument_list;
			for (p_named_argument_list = this; p_named_argument_list != null; p_named_argument_list = p_named_argument_list.m_named_argument_list)
				stack.Push (p_named_argument_list);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule named-argument-list

		// counter of all nodes associated with syntax rule named-argument-list
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule named-argument-list
		[DataMember (Name = "m_named_argument")] public named_argument m_named_argument { get; private set; }
		[DataMember (Name = "m_named_argument_list")] public named_argument_list m_named_argument_list { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule named-argument-list

		// delegate function (callback) prototype associated with syntax rule named-argument-list
		public delegate bool named_argument_list_Callback (SyntaxTreeCallbackReason reason, named_argument_list.production_kind kind, named_argument_list p_named_argument_list);

		// event associated with syntax rule named-argument-list
		public event named_argument_list_Callback named_argument_list_Event;

		// event trigger associated with syntax rule named-argument-list
		public bool Raise_named_argument_list_Event (SyntaxTreeCallbackReason reason, named_argument_list.production_kind kind, named_argument_list p_named_argument_list)
		{
			bool? status = named_argument_list_Event?.Invoke (reason, kind, p_named_argument_list);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule named-argument-list
		//
		// traverse syntax tree node associated with any production of syntax rule named-argument-list
		//

		public void Traverse (named_argument_list p_named_argument_list)
		{
			if (p_named_argument_list.isLocked())
				return;
			if (Raise_named_argument_list_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (named_argument_list.production_kind) p_named_argument_list.kind, p_named_argument_list))
				p_named_argument_list.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					named_argument_list.production_kind kind = (named_argument_list.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_named_argument_list_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case named_argument_list.production_kind.g_named_argument_list_1:
								// traverse syntax tree node associated with production
								// named-argument-list: named-argument

								if (Raise_named_argument_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_named_argument);
								node.turn_inc ();
								Raise_named_argument_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case named_argument_list.production_kind.g_named_argument_list_2:
								// traverse syntax tree node associated with production
								// named-argument-list: named-argument-list ',' named-argument Left

								if (Raise_named_argument_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_named_argument_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_named_argument);
								node.turn_inc ();
								Raise_named_argument_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_named_argument_list_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_named_argument_list_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (named_argument_list.production_kind) p_named_argument_list.kind, p_named_argument_list);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule named-argument-list
		//

		public void TraverseCommon (named_argument_list p_named_argument_list)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_named_argument_list.kind, p_named_argument_list))
				p_named_argument_list.Iterate (null, (node, appData) =>
				{
					named_argument_list.production_kind kind = (named_argument_list.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case named_argument_list.production_kind.g_named_argument_list_1:
							// traverse syntax tree node associated with production
							// named-argument-list: named-argument

							TraverseCommon (node.m_named_argument);
							break;
						case named_argument_list.production_kind.g_named_argument_list_2:
							// traverse syntax tree node associated with production
							// named-argument-list: named-argument-list ',' named-argument Left

							TraverseCommon (node.m_comma);
							TraverseCommon (node.m_named_argument);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_named_argument_list.kind, p_named_argument_list);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule named-argument-list

		//
		// create syntax tree node associated with production
		// named-argument-list: named-argument

		//

		public named_argument_list named_argument_list_1 (named_argument p_named_argument)
		{
			named_argument_list p_named_argument_list_ref = new named_argument_list(p_named_argument);
			p_named_argument.parent = p_named_argument_list_ref;
			Raise_named_argument_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, named_argument_list.production_kind.g_named_argument_list_1, p_named_argument_list_ref);
			return p_named_argument_list_ref;
		}

		//
		// create syntax tree node associated with production
		// named-argument-list: named-argument-list ',' named-argument Left

		//

		public named_argument_list named_argument_list_2 (named_argument_list p_named_argument_list, SyntaxTreeToken p_token, named_argument p_named_argument)
		{
			named_argument_list p_named_argument_list_ref = new named_argument_list(p_named_argument_list, p_token, p_named_argument);
			p_named_argument_list.parent = p_named_argument_list_ref;
			p_token.parent = p_named_argument_list_ref;
			p_named_argument.parent = p_named_argument_list_ref;
			Raise_named_argument_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, named_argument_list.production_kind.g_named_argument_list_2, p_named_argument_list_ref);
			return p_named_argument_list_ref;
		}
		#endregion
	};
}
