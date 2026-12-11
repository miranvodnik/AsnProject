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
	// class associated with syntax rule local-variable-declarators
	//

	[DataContract]
	public class	local_variable_declarators : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule local-variable-declarators
		public enum production_kind : ushort	// enumerated production(s) of syntax rule local-variable-declarators
		{
			g_local_variable_declarators_1 = 1,	// local-variable-declarator

			g_local_variable_declarators_2 = 2,	// local-variable-declarators ',' local-variable-declarator Left

		};
		#endregion
		#region production markers associated with the syntax rule local-variable-declarators

		// markers associated with production: local-variable-declarators -> local-variable-declarator

		public enum production_marker_1 : ushort
		{
			m_local_variable_declarator,
			final
		};

		// markers associated with production: local-variable-declarators -> local-variable-declarators ',' local-variable-declarator Left

		public enum production_marker_2 : ushort
		{
			m_local_variable_declarators,
			m_local_variable_declarator,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule local-variable-declarators

		// Constructor declaration(s) associated with production(s) of syntax rule local-variable-declarators

		//
		// Constructor associated with the following production(s)
		// local-variable-declarators -> local-variable-declarator

		//

		public local_variable_declarators (local_variable_declarator p_local_variable_declarator) : base ((uint) ProductionID._local_variable_declarators_ID, (uint) production_kind.g_local_variable_declarators_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_local_variable_declarator = p_local_variable_declarator;
		}

		//
		// Constructor associated with the following production(s)
		// local-variable-declarators -> local-variable-declarators ',' local-variable-declarator Left

		//

		public local_variable_declarators (local_variable_declarators p_local_variable_declarators, SyntaxTreeToken p_token, local_variable_declarator p_local_variable_declarator) : base ((uint) ProductionID._local_variable_declarators_ID, (uint) production_kind.g_local_variable_declarators_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_local_variable_declarators = p_local_variable_declarators;
			children[1] = m_comma = p_token;
			children[2] = m_local_variable_declarator = p_local_variable_declarator;
		}

		public local_variable_declarators () { }

		// Copy constructor

		public local_variable_declarators (local_variable_declarators p_local_variable_declarators) : base (p_local_variable_declarators.id, p_local_variable_declarators.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_local_variable_declarators.appInfo;
			switch ((production_kind) p_local_variable_declarators.kind)
			{
				case production_kind.g_local_variable_declarators_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_local_variable_declarator = (p_local_variable_declarators.m_local_variable_declarator != null) ? new local_variable_declarator (p_local_variable_declarators.m_local_variable_declarator) : null) != null) m_local_variable_declarator.parent = this;
					break;
				case production_kind.g_local_variable_declarators_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_local_variable_declarators = (p_local_variable_declarators.m_local_variable_declarators != null) ? new local_variable_declarators (p_local_variable_declarators.m_local_variable_declarators) : null) != null) m_local_variable_declarators.parent = this;
					if ((children [1] = m_comma = (p_local_variable_declarators.m_comma != null) ? new SyntaxTreeToken (p_local_variable_declarators.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_local_variable_declarator = (p_local_variable_declarators.m_local_variable_declarator != null) ? new local_variable_declarator (p_local_variable_declarators.m_local_variable_declarator) : null) != null) m_local_variable_declarator.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "local_variable_declarators" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new local_variable_declarators (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_local_variable_declarator?.Dispose ();
				node.m_comma?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule local-variable-declarators

		// Content changing function(s) associated with production(s) of syntax rule local-variable-declarators

		//
		// Content changing function associated with following production(s)
		// local-variable-declarators -> local-variable-declarator

		//

		public void change(local_variable_declarator p_local_variable_declarator)
		{
			_init ();
			this.kind = (uint) production_kind.g_local_variable_declarators_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_local_variable_declarator = p_local_variable_declarator;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// local-variable-declarators -> local-variable-declarators ',' local-variable-declarator Left

		//

		public void change(local_variable_declarators p_local_variable_declarators, SyntaxTreeToken p_token, local_variable_declarator p_local_variable_declarator)
		{
			_init ();
			this.kind = (uint) production_kind.g_local_variable_declarators_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_local_variable_declarators = p_local_variable_declarators;
			children [1] = m_comma = p_token;
			children [2] = m_local_variable_declarator = p_local_variable_declarator;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule local-variable-declarators
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_local_variable_declarator != null) && node.m_local_variable_declarator.checkInclusion (element) ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule local-variable-declarators

		//
		// emit production tree node associated with any production of syntax rule local-variable-declarators
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_local_variable_declarators_1:
						// emit syntax tree node associated with production
						// local-variable-declarators: local-variable-declarator

						s += " " + node.m_local_variable_declarator.Emit (depth - 1);
						break;
					case production_kind.g_local_variable_declarators_2:
						// emit syntax tree node associated with production
						// local-variable-declarators: local-variable-declarators ',' local-variable-declarator Left

						s += " " + node.m_comma.Emit (depth - 1);
						s += " " + node.m_local_variable_declarator.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule local-variable-declarators
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "local_variable_declarators (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_local_variable_declarators_1:
						// emit syntax tree node associated with production
						// local-variable-declarators: local-variable-declarator

						str += node.m_local_variable_declarator.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_local_variable_declarators_2:
						// emit syntax tree node associated with production
						// local-variable-declarators: local-variable-declarators ',' local-variable-declarator Left

						str += ' ';
						str += "comma";
						str += ' ';
						str += node.m_local_variable_declarator.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule local-variable-declarators

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule local-variable-declarators with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					local_variable_declarators.production_kind kind = (local_variable_declarators.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case local_variable_declarators.production_kind.g_local_variable_declarators_1:
							// traverse syntax tree node associated with production
							// local-variable-declarators: local-variable-declarator

							node.m_local_variable_declarator.Visit (visitor, appData);
							break;
						case local_variable_declarators.production_kind.g_local_variable_declarators_2:
							// traverse syntax tree node associated with production
							// local-variable-declarators: local-variable-declarators ',' local-variable-declarator Left

							node.m_comma.Visit (visitor, appData);
							node.m_local_variable_declarator.Visit (visitor, appData);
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
			for (local_variable_declarators node = this; node != null; node = node.m_local_variable_declarators)
			{
				node.parent = parent;
				node.m_local_variable_declarator?.reparent (parent);
				node.m_comma?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule local-variable-declarators
		//

		public void _init ()
		{
			m_local_variable_declarator = null;
			m_local_variable_declarators = null;
			m_comma = null;
		}

		public delegate object IteratorDelegate (local_variable_declarators p_local_variable_declarators, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<local_variable_declarators> stack = new Stack<local_variable_declarators> ();
			local_variable_declarators p_local_variable_declarators;
			for (p_local_variable_declarators = this; p_local_variable_declarators != null; p_local_variable_declarators = p_local_variable_declarators.m_local_variable_declarators)
				stack.Push (p_local_variable_declarators);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule local-variable-declarators

		// counter of all nodes associated with syntax rule local-variable-declarators
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule local-variable-declarators
		[DataMember (Name = "m_local_variable_declarator")] public local_variable_declarator m_local_variable_declarator { get; private set; }
		[DataMember (Name = "m_local_variable_declarators")] public local_variable_declarators m_local_variable_declarators { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule local-variable-declarators

		// delegate function (callback) prototype associated with syntax rule local-variable-declarators
		public delegate bool local_variable_declarators_Callback (SyntaxTreeCallbackReason reason, local_variable_declarators.production_kind kind, local_variable_declarators p_local_variable_declarators);

		// event associated with syntax rule local-variable-declarators
		public event local_variable_declarators_Callback local_variable_declarators_Event;

		// event trigger associated with syntax rule local-variable-declarators
		public bool Raise_local_variable_declarators_Event (SyntaxTreeCallbackReason reason, local_variable_declarators.production_kind kind, local_variable_declarators p_local_variable_declarators)
		{
			bool? status = local_variable_declarators_Event?.Invoke (reason, kind, p_local_variable_declarators);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule local-variable-declarators
		//
		// traverse syntax tree node associated with any production of syntax rule local-variable-declarators
		//

		public void Traverse (local_variable_declarators p_local_variable_declarators)
		{
			if (p_local_variable_declarators.isLocked())
				return;
			if (Raise_local_variable_declarators_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (local_variable_declarators.production_kind) p_local_variable_declarators.kind, p_local_variable_declarators))
				p_local_variable_declarators.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					local_variable_declarators.production_kind kind = (local_variable_declarators.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_local_variable_declarators_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case local_variable_declarators.production_kind.g_local_variable_declarators_1:
								// traverse syntax tree node associated with production
								// local-variable-declarators: local-variable-declarator

								if (Raise_local_variable_declarators_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_local_variable_declarator);
								node.turn_inc ();
								Raise_local_variable_declarators_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case local_variable_declarators.production_kind.g_local_variable_declarators_2:
								// traverse syntax tree node associated with production
								// local-variable-declarators: local-variable-declarators ',' local-variable-declarator Left

								if (Raise_local_variable_declarators_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_local_variable_declarators_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_local_variable_declarator);
								node.turn_inc ();
								Raise_local_variable_declarators_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_local_variable_declarators_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_local_variable_declarators_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (local_variable_declarators.production_kind) p_local_variable_declarators.kind, p_local_variable_declarators);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule local-variable-declarators
		//

		public void TraverseCommon (local_variable_declarators p_local_variable_declarators)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_local_variable_declarators.kind, p_local_variable_declarators))
				p_local_variable_declarators.Iterate (null, (node, appData) =>
				{
					local_variable_declarators.production_kind kind = (local_variable_declarators.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case local_variable_declarators.production_kind.g_local_variable_declarators_1:
							// traverse syntax tree node associated with production
							// local-variable-declarators: local-variable-declarator

							TraverseCommon (node.m_local_variable_declarator);
							break;
						case local_variable_declarators.production_kind.g_local_variable_declarators_2:
							// traverse syntax tree node associated with production
							// local-variable-declarators: local-variable-declarators ',' local-variable-declarator Left

							TraverseCommon (node.m_comma);
							TraverseCommon (node.m_local_variable_declarator);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_local_variable_declarators.kind, p_local_variable_declarators);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule local-variable-declarators

		//
		// create syntax tree node associated with production
		// local-variable-declarators: local-variable-declarator

		//

		public local_variable_declarators local_variable_declarators_1 (local_variable_declarator p_local_variable_declarator)
		{
			local_variable_declarators p_local_variable_declarators_ref = new local_variable_declarators(p_local_variable_declarator);
			p_local_variable_declarator.parent = p_local_variable_declarators_ref;
			Raise_local_variable_declarators_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, local_variable_declarators.production_kind.g_local_variable_declarators_1, p_local_variable_declarators_ref);
			return p_local_variable_declarators_ref;
		}

		//
		// create syntax tree node associated with production
		// local-variable-declarators: local-variable-declarators ',' local-variable-declarator Left

		//

		public local_variable_declarators local_variable_declarators_2 (local_variable_declarators p_local_variable_declarators, SyntaxTreeToken p_token, local_variable_declarator p_local_variable_declarator)
		{
			local_variable_declarators p_local_variable_declarators_ref = new local_variable_declarators(p_local_variable_declarators, p_token, p_local_variable_declarator);
			p_local_variable_declarators.parent = p_local_variable_declarators_ref;
			p_token.parent = p_local_variable_declarators_ref;
			p_local_variable_declarator.parent = p_local_variable_declarators_ref;
			Raise_local_variable_declarators_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, local_variable_declarators.production_kind.g_local_variable_declarators_2, p_local_variable_declarators_ref);
			return p_local_variable_declarators_ref;
		}
		#endregion
	};
}
