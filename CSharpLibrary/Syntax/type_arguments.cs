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
	// class associated with syntax rule type-arguments
	//

	[DataContract]
	public class	type_arguments : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule type-arguments
		public enum production_kind : ushort	// enumerated production(s) of syntax rule type-arguments
		{
			g_type_arguments_1 = 1,	// type-argument

			g_type_arguments_2 = 2,	// type-arguments ',' type-argument Left

		};
		#endregion
		#region production markers associated with the syntax rule type-arguments

		// markers associated with production: type-arguments -> type-argument

		public enum production_marker_1 : ushort
		{
			m_type_argument,
			final
		};

		// markers associated with production: type-arguments -> type-arguments ',' type-argument Left

		public enum production_marker_2 : ushort
		{
			m_type_arguments,
			m_type_argument,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule type-arguments

		// Constructor declaration(s) associated with production(s) of syntax rule type-arguments

		//
		// Constructor associated with the following production(s)
		// type-arguments -> type-argument

		//

		public type_arguments (type_argument p_type_argument) : base ((uint) ProductionID._type_arguments_ID, (uint) production_kind.g_type_arguments_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_type_argument = p_type_argument;
		}

		//
		// Constructor associated with the following production(s)
		// type-arguments -> type-arguments ',' type-argument Left

		//

		public type_arguments (type_arguments p_type_arguments, SyntaxTreeToken p_token, type_argument p_type_argument) : base ((uint) ProductionID._type_arguments_ID, (uint) production_kind.g_type_arguments_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_type_arguments = p_type_arguments;
			children[1] = m_comma = p_token;
			children[2] = m_type_argument = p_type_argument;
		}

		public type_arguments () { }

		// Copy constructor

		public type_arguments (type_arguments p_type_arguments) : base (p_type_arguments.id, p_type_arguments.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_type_arguments.appInfo;
			switch ((production_kind) p_type_arguments.kind)
			{
				case production_kind.g_type_arguments_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_type_argument = (p_type_arguments.m_type_argument != null) ? new type_argument (p_type_arguments.m_type_argument) : null) != null) m_type_argument.parent = this;
					break;
				case production_kind.g_type_arguments_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_type_arguments = (p_type_arguments.m_type_arguments != null) ? new type_arguments (p_type_arguments.m_type_arguments) : null) != null) m_type_arguments.parent = this;
					if ((children [1] = m_comma = (p_type_arguments.m_comma != null) ? new SyntaxTreeToken (p_type_arguments.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_type_argument = (p_type_arguments.m_type_argument != null) ? new type_argument (p_type_arguments.m_type_argument) : null) != null) m_type_argument.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "type_arguments" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new type_arguments (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_type_argument?.Dispose ();
				node.m_comma?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule type-arguments

		// Content changing function(s) associated with production(s) of syntax rule type-arguments

		//
		// Content changing function associated with following production(s)
		// type-arguments -> type-argument

		//

		public void change(type_argument p_type_argument)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_arguments_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_type_argument = p_type_argument;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// type-arguments -> type-arguments ',' type-argument Left

		//

		public void change(type_arguments p_type_arguments, SyntaxTreeToken p_token, type_argument p_type_argument)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_arguments_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_type_arguments = p_type_arguments;
			children [1] = m_comma = p_token;
			children [2] = m_type_argument = p_type_argument;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule type-arguments
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_type_argument != null) && node.m_type_argument.checkInclusion (element) ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule type-arguments

		//
		// emit production tree node associated with any production of syntax rule type-arguments
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_type_arguments_1:
						// emit syntax tree node associated with production
						// type-arguments: type-argument

						s += " " + node.m_type_argument.Emit (depth - 1);
						break;
					case production_kind.g_type_arguments_2:
						// emit syntax tree node associated with production
						// type-arguments: type-arguments ',' type-argument Left

						s += " " + node.m_comma.Emit (depth - 1);
						s += " " + node.m_type_argument.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule type-arguments
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "type_arguments (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_type_arguments_1:
						// emit syntax tree node associated with production
						// type-arguments: type-argument

						str += node.m_type_argument.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_type_arguments_2:
						// emit syntax tree node associated with production
						// type-arguments: type-arguments ',' type-argument Left

						str += ' ';
						str += "comma";
						str += ' ';
						str += node.m_type_argument.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule type-arguments

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule type-arguments with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					type_arguments.production_kind kind = (type_arguments.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case type_arguments.production_kind.g_type_arguments_1:
							// traverse syntax tree node associated with production
							// type-arguments: type-argument

							node.m_type_argument.Visit (visitor, appData);
							break;
						case type_arguments.production_kind.g_type_arguments_2:
							// traverse syntax tree node associated with production
							// type-arguments: type-arguments ',' type-argument Left

							node.m_comma.Visit (visitor, appData);
							node.m_type_argument.Visit (visitor, appData);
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
			for (type_arguments node = this; node != null; node = node.m_type_arguments)
			{
				node.parent = parent;
				node.m_type_argument?.reparent (parent);
				node.m_comma?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule type-arguments
		//

		public void _init ()
		{
			m_type_argument = null;
			m_type_arguments = null;
			m_comma = null;
		}

		public delegate object IteratorDelegate (type_arguments p_type_arguments, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<type_arguments> stack = new Stack<type_arguments> ();
			type_arguments p_type_arguments;
			for (p_type_arguments = this; p_type_arguments != null; p_type_arguments = p_type_arguments.m_type_arguments)
				stack.Push (p_type_arguments);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule type-arguments

		// counter of all nodes associated with syntax rule type-arguments
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule type-arguments
		[DataMember (Name = "m_type_argument")] public type_argument m_type_argument { get; private set; }
		[DataMember (Name = "m_type_arguments")] public type_arguments m_type_arguments { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule type-arguments

		// delegate function (callback) prototype associated with syntax rule type-arguments
		public delegate bool type_arguments_Callback (SyntaxTreeCallbackReason reason, type_arguments.production_kind kind, type_arguments p_type_arguments);

		// event associated with syntax rule type-arguments
		public event type_arguments_Callback type_arguments_Event;

		// event trigger associated with syntax rule type-arguments
		public bool Raise_type_arguments_Event (SyntaxTreeCallbackReason reason, type_arguments.production_kind kind, type_arguments p_type_arguments)
		{
			bool? status = type_arguments_Event?.Invoke (reason, kind, p_type_arguments);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule type-arguments
		//
		// traverse syntax tree node associated with any production of syntax rule type-arguments
		//

		public void Traverse (type_arguments p_type_arguments)
		{
			if (p_type_arguments.isLocked())
				return;
			if (Raise_type_arguments_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (type_arguments.production_kind) p_type_arguments.kind, p_type_arguments))
				p_type_arguments.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					type_arguments.production_kind kind = (type_arguments.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_type_arguments_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case type_arguments.production_kind.g_type_arguments_1:
								// traverse syntax tree node associated with production
								// type-arguments: type-argument

								if (Raise_type_arguments_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_type_argument);
								node.turn_inc ();
								Raise_type_arguments_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case type_arguments.production_kind.g_type_arguments_2:
								// traverse syntax tree node associated with production
								// type-arguments: type-arguments ',' type-argument Left

								if (Raise_type_arguments_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_type_arguments_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_type_argument);
								node.turn_inc ();
								Raise_type_arguments_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_type_arguments_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_type_arguments_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (type_arguments.production_kind) p_type_arguments.kind, p_type_arguments);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule type-arguments
		//

		public void TraverseCommon (type_arguments p_type_arguments)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_type_arguments.kind, p_type_arguments))
				p_type_arguments.Iterate (null, (node, appData) =>
				{
					type_arguments.production_kind kind = (type_arguments.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case type_arguments.production_kind.g_type_arguments_1:
							// traverse syntax tree node associated with production
							// type-arguments: type-argument

							TraverseCommon (node.m_type_argument);
							break;
						case type_arguments.production_kind.g_type_arguments_2:
							// traverse syntax tree node associated with production
							// type-arguments: type-arguments ',' type-argument Left

							TraverseCommon (node.m_comma);
							TraverseCommon (node.m_type_argument);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_type_arguments.kind, p_type_arguments);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule type-arguments

		//
		// create syntax tree node associated with production
		// type-arguments: type-argument

		//

		public type_arguments type_arguments_1 (type_argument p_type_argument)
		{
			type_arguments p_type_arguments_ref = new type_arguments(p_type_argument);
			p_type_argument.parent = p_type_arguments_ref;
			Raise_type_arguments_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type_arguments.production_kind.g_type_arguments_1, p_type_arguments_ref);
			return p_type_arguments_ref;
		}

		//
		// create syntax tree node associated with production
		// type-arguments: type-arguments ',' type-argument Left

		//

		public type_arguments type_arguments_2 (type_arguments p_type_arguments, SyntaxTreeToken p_token, type_argument p_type_argument)
		{
			type_arguments p_type_arguments_ref = new type_arguments(p_type_arguments, p_token, p_type_argument);
			p_type_arguments.parent = p_type_arguments_ref;
			p_token.parent = p_type_arguments_ref;
			p_type_argument.parent = p_type_arguments_ref;
			Raise_type_arguments_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type_arguments.production_kind.g_type_arguments_2, p_type_arguments_ref);
			return p_type_arguments_ref;
		}
		#endregion
	};
}
