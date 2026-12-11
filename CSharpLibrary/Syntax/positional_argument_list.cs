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
	// class associated with syntax rule positional-argument-list
	//

	[DataContract]
	public class	positional_argument_list : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule positional-argument-list
		public enum production_kind : ushort	// enumerated production(s) of syntax rule positional-argument-list
		{
			g_positional_argument_list_1 = 1,	// positional-argument

			g_positional_argument_list_2 = 2,	// positional-argument-list ',' positional-argument Left

		};
		#endregion
		#region production markers associated with the syntax rule positional-argument-list

		// markers associated with production: positional-argument-list -> positional-argument

		public enum production_marker_1 : ushort
		{
			m_positional_argument,
			final
		};

		// markers associated with production: positional-argument-list -> positional-argument-list ',' positional-argument Left

		public enum production_marker_2 : ushort
		{
			m_positional_argument_list,
			m_positional_argument,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule positional-argument-list

		// Constructor declaration(s) associated with production(s) of syntax rule positional-argument-list

		//
		// Constructor associated with the following production(s)
		// positional-argument-list -> positional-argument

		//

		public positional_argument_list (positional_argument p_positional_argument) : base ((uint) ProductionID._positional_argument_list_ID, (uint) production_kind.g_positional_argument_list_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_positional_argument = p_positional_argument;
		}

		//
		// Constructor associated with the following production(s)
		// positional-argument-list -> positional-argument-list ',' positional-argument Left

		//

		public positional_argument_list (positional_argument_list p_positional_argument_list, SyntaxTreeToken p_token, positional_argument p_positional_argument) : base ((uint) ProductionID._positional_argument_list_ID, (uint) production_kind.g_positional_argument_list_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_positional_argument_list = p_positional_argument_list;
			children[1] = m_comma = p_token;
			children[2] = m_positional_argument = p_positional_argument;
		}

		public positional_argument_list () { }

		// Copy constructor

		public positional_argument_list (positional_argument_list p_positional_argument_list) : base (p_positional_argument_list.id, p_positional_argument_list.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_positional_argument_list.appInfo;
			switch ((production_kind) p_positional_argument_list.kind)
			{
				case production_kind.g_positional_argument_list_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_positional_argument = (p_positional_argument_list.m_positional_argument != null) ? new positional_argument (p_positional_argument_list.m_positional_argument) : null) != null) m_positional_argument.parent = this;
					break;
				case production_kind.g_positional_argument_list_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_positional_argument_list = (p_positional_argument_list.m_positional_argument_list != null) ? new positional_argument_list (p_positional_argument_list.m_positional_argument_list) : null) != null) m_positional_argument_list.parent = this;
					if ((children [1] = m_comma = (p_positional_argument_list.m_comma != null) ? new SyntaxTreeToken (p_positional_argument_list.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_positional_argument = (p_positional_argument_list.m_positional_argument != null) ? new positional_argument (p_positional_argument_list.m_positional_argument) : null) != null) m_positional_argument.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "positional_argument_list" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new positional_argument_list (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_positional_argument?.Dispose ();
				node.m_comma?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule positional-argument-list

		// Content changing function(s) associated with production(s) of syntax rule positional-argument-list

		//
		// Content changing function associated with following production(s)
		// positional-argument-list -> positional-argument

		//

		public void change(positional_argument p_positional_argument)
		{
			_init ();
			this.kind = (uint) production_kind.g_positional_argument_list_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_positional_argument = p_positional_argument;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// positional-argument-list -> positional-argument-list ',' positional-argument Left

		//

		public void change(positional_argument_list p_positional_argument_list, SyntaxTreeToken p_token, positional_argument p_positional_argument)
		{
			_init ();
			this.kind = (uint) production_kind.g_positional_argument_list_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_positional_argument_list = p_positional_argument_list;
			children [1] = m_comma = p_token;
			children [2] = m_positional_argument = p_positional_argument;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule positional-argument-list
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_positional_argument != null) && node.m_positional_argument.checkInclusion (element) ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule positional-argument-list

		//
		// emit production tree node associated with any production of syntax rule positional-argument-list
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_positional_argument_list_1:
						// emit syntax tree node associated with production
						// positional-argument-list: positional-argument

						s += " " + node.m_positional_argument.Emit (depth - 1);
						break;
					case production_kind.g_positional_argument_list_2:
						// emit syntax tree node associated with production
						// positional-argument-list: positional-argument-list ',' positional-argument Left

						s += " " + node.m_comma.Emit (depth - 1);
						s += " " + node.m_positional_argument.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule positional-argument-list
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "positional_argument_list (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_positional_argument_list_1:
						// emit syntax tree node associated with production
						// positional-argument-list: positional-argument

						str += node.m_positional_argument.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_positional_argument_list_2:
						// emit syntax tree node associated with production
						// positional-argument-list: positional-argument-list ',' positional-argument Left

						str += ' ';
						str += "comma";
						str += ' ';
						str += node.m_positional_argument.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule positional-argument-list

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule positional-argument-list with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					positional_argument_list.production_kind kind = (positional_argument_list.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case positional_argument_list.production_kind.g_positional_argument_list_1:
							// traverse syntax tree node associated with production
							// positional-argument-list: positional-argument

							node.m_positional_argument.Visit (visitor, appData);
							break;
						case positional_argument_list.production_kind.g_positional_argument_list_2:
							// traverse syntax tree node associated with production
							// positional-argument-list: positional-argument-list ',' positional-argument Left

							node.m_comma.Visit (visitor, appData);
							node.m_positional_argument.Visit (visitor, appData);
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
			for (positional_argument_list node = this; node != null; node = node.m_positional_argument_list)
			{
				node.parent = parent;
				node.m_positional_argument?.reparent (parent);
				node.m_comma?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule positional-argument-list
		//

		public void _init ()
		{
			m_positional_argument = null;
			m_positional_argument_list = null;
			m_comma = null;
		}

		public delegate object IteratorDelegate (positional_argument_list p_positional_argument_list, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<positional_argument_list> stack = new Stack<positional_argument_list> ();
			positional_argument_list p_positional_argument_list;
			for (p_positional_argument_list = this; p_positional_argument_list != null; p_positional_argument_list = p_positional_argument_list.m_positional_argument_list)
				stack.Push (p_positional_argument_list);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule positional-argument-list

		// counter of all nodes associated with syntax rule positional-argument-list
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule positional-argument-list
		[DataMember (Name = "m_positional_argument")] public positional_argument m_positional_argument { get; private set; }
		[DataMember (Name = "m_positional_argument_list")] public positional_argument_list m_positional_argument_list { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule positional-argument-list

		// delegate function (callback) prototype associated with syntax rule positional-argument-list
		public delegate bool positional_argument_list_Callback (SyntaxTreeCallbackReason reason, positional_argument_list.production_kind kind, positional_argument_list p_positional_argument_list);

		// event associated with syntax rule positional-argument-list
		public event positional_argument_list_Callback positional_argument_list_Event;

		// event trigger associated with syntax rule positional-argument-list
		public bool Raise_positional_argument_list_Event (SyntaxTreeCallbackReason reason, positional_argument_list.production_kind kind, positional_argument_list p_positional_argument_list)
		{
			bool? status = positional_argument_list_Event?.Invoke (reason, kind, p_positional_argument_list);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule positional-argument-list
		//
		// traverse syntax tree node associated with any production of syntax rule positional-argument-list
		//

		public void Traverse (positional_argument_list p_positional_argument_list)
		{
			if (p_positional_argument_list.isLocked())
				return;
			if (Raise_positional_argument_list_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (positional_argument_list.production_kind) p_positional_argument_list.kind, p_positional_argument_list))
				p_positional_argument_list.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					positional_argument_list.production_kind kind = (positional_argument_list.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_positional_argument_list_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case positional_argument_list.production_kind.g_positional_argument_list_1:
								// traverse syntax tree node associated with production
								// positional-argument-list: positional-argument

								if (Raise_positional_argument_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_positional_argument);
								node.turn_inc ();
								Raise_positional_argument_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case positional_argument_list.production_kind.g_positional_argument_list_2:
								// traverse syntax tree node associated with production
								// positional-argument-list: positional-argument-list ',' positional-argument Left

								if (Raise_positional_argument_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_positional_argument_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_positional_argument);
								node.turn_inc ();
								Raise_positional_argument_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_positional_argument_list_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_positional_argument_list_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (positional_argument_list.production_kind) p_positional_argument_list.kind, p_positional_argument_list);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule positional-argument-list
		//

		public void TraverseCommon (positional_argument_list p_positional_argument_list)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_positional_argument_list.kind, p_positional_argument_list))
				p_positional_argument_list.Iterate (null, (node, appData) =>
				{
					positional_argument_list.production_kind kind = (positional_argument_list.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case positional_argument_list.production_kind.g_positional_argument_list_1:
							// traverse syntax tree node associated with production
							// positional-argument-list: positional-argument

							TraverseCommon (node.m_positional_argument);
							break;
						case positional_argument_list.production_kind.g_positional_argument_list_2:
							// traverse syntax tree node associated with production
							// positional-argument-list: positional-argument-list ',' positional-argument Left

							TraverseCommon (node.m_comma);
							TraverseCommon (node.m_positional_argument);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_positional_argument_list.kind, p_positional_argument_list);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule positional-argument-list

		//
		// create syntax tree node associated with production
		// positional-argument-list: positional-argument

		//

		public positional_argument_list positional_argument_list_1 (positional_argument p_positional_argument)
		{
			positional_argument_list p_positional_argument_list_ref = new positional_argument_list(p_positional_argument);
			p_positional_argument.parent = p_positional_argument_list_ref;
			Raise_positional_argument_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, positional_argument_list.production_kind.g_positional_argument_list_1, p_positional_argument_list_ref);
			return p_positional_argument_list_ref;
		}

		//
		// create syntax tree node associated with production
		// positional-argument-list: positional-argument-list ',' positional-argument Left

		//

		public positional_argument_list positional_argument_list_2 (positional_argument_list p_positional_argument_list, SyntaxTreeToken p_token, positional_argument p_positional_argument)
		{
			positional_argument_list p_positional_argument_list_ref = new positional_argument_list(p_positional_argument_list, p_token, p_positional_argument);
			p_positional_argument_list.parent = p_positional_argument_list_ref;
			p_token.parent = p_positional_argument_list_ref;
			p_positional_argument.parent = p_positional_argument_list_ref;
			Raise_positional_argument_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, positional_argument_list.production_kind.g_positional_argument_list_2, p_positional_argument_list_ref);
			return p_positional_argument_list_ref;
		}
		#endregion
	};
}
