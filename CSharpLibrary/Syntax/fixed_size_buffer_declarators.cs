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
	// class associated with syntax rule fixed-size-buffer-declarators
	//

	[DataContract]
	public class	fixed_size_buffer_declarators : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule fixed-size-buffer-declarators
		public enum production_kind : ushort	// enumerated production(s) of syntax rule fixed-size-buffer-declarators
		{
			g_fixed_size_buffer_declarators_1 = 1,	// ','

			g_fixed_size_buffer_declarators_2 = 2,	// fixed-size-buffer-declarators fixed-size-buffer-declarator ',' Left

		};
		#endregion
		#region production markers associated with the syntax rule fixed-size-buffer-declarators

		// markers associated with production: fixed-size-buffer-declarators -> ','

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: fixed-size-buffer-declarators -> fixed-size-buffer-declarators fixed-size-buffer-declarator ',' Left

		public enum production_marker_2 : ushort
		{
			m_fixed_size_buffer_declarators,
			m_fixed_size_buffer_declarator,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule fixed-size-buffer-declarators

		// Constructor declaration(s) associated with production(s) of syntax rule fixed-size-buffer-declarators

		//
		// Constructor associated with the following production(s)
		// fixed-size-buffer-declarators -> ','

		//

		public fixed_size_buffer_declarators (SyntaxTreeToken p_token) : base ((uint) ProductionID._fixed_size_buffer_declarators_ID, (uint) production_kind.g_fixed_size_buffer_declarators_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_comma = p_token;
		}

		//
		// Constructor associated with the following production(s)
		// fixed-size-buffer-declarators -> fixed-size-buffer-declarators fixed-size-buffer-declarator ',' Left

		//

		public fixed_size_buffer_declarators (fixed_size_buffer_declarators p_fixed_size_buffer_declarators, fixed_size_buffer_declarator p_fixed_size_buffer_declarator, SyntaxTreeToken p_token) : base ((uint) ProductionID._fixed_size_buffer_declarators_ID, (uint) production_kind.g_fixed_size_buffer_declarators_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_fixed_size_buffer_declarators = p_fixed_size_buffer_declarators;
			children[1] = m_fixed_size_buffer_declarator = p_fixed_size_buffer_declarator;
			children[2] = m_comma = p_token;
		}

		public fixed_size_buffer_declarators () { }

		// Copy constructor

		public fixed_size_buffer_declarators (fixed_size_buffer_declarators p_fixed_size_buffer_declarators) : base (p_fixed_size_buffer_declarators.id, p_fixed_size_buffer_declarators.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_fixed_size_buffer_declarators.appInfo;
			switch ((production_kind) p_fixed_size_buffer_declarators.kind)
			{
				case production_kind.g_fixed_size_buffer_declarators_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_comma = (p_fixed_size_buffer_declarators.m_comma != null) ? new SyntaxTreeToken (p_fixed_size_buffer_declarators.m_comma) : null) != null) m_comma.parent = this;
					break;
				case production_kind.g_fixed_size_buffer_declarators_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_fixed_size_buffer_declarators = (p_fixed_size_buffer_declarators.m_fixed_size_buffer_declarators != null) ? new fixed_size_buffer_declarators (p_fixed_size_buffer_declarators.m_fixed_size_buffer_declarators) : null) != null) m_fixed_size_buffer_declarators.parent = this;
					if ((children [1] = m_fixed_size_buffer_declarator = (p_fixed_size_buffer_declarators.m_fixed_size_buffer_declarator != null) ? new fixed_size_buffer_declarator (p_fixed_size_buffer_declarators.m_fixed_size_buffer_declarator) : null) != null) m_fixed_size_buffer_declarator.parent = this;
					if ((children [2] = m_comma = (p_fixed_size_buffer_declarators.m_comma != null) ? new SyntaxTreeToken (p_fixed_size_buffer_declarators.m_comma) : null) != null) m_comma.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "fixed_size_buffer_declarators" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new fixed_size_buffer_declarators (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_comma?.Dispose ();
				node.m_fixed_size_buffer_declarator?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule fixed-size-buffer-declarators

		// Content changing function(s) associated with production(s) of syntax rule fixed-size-buffer-declarators

		//
		// Content changing function associated with following production(s)
		// fixed-size-buffer-declarators -> ','

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_fixed_size_buffer_declarators_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_comma = p_token;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// fixed-size-buffer-declarators -> fixed-size-buffer-declarators fixed-size-buffer-declarator ',' Left

		//

		public void change(fixed_size_buffer_declarators p_fixed_size_buffer_declarators, fixed_size_buffer_declarator p_fixed_size_buffer_declarator, SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_fixed_size_buffer_declarators_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_fixed_size_buffer_declarators = p_fixed_size_buffer_declarators;
			children [1] = m_fixed_size_buffer_declarator = p_fixed_size_buffer_declarator;
			children [2] = m_comma = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule fixed-size-buffer-declarators
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					(node.m_fixed_size_buffer_declarator != null) && node.m_fixed_size_buffer_declarator.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule fixed-size-buffer-declarators

		//
		// emit production tree node associated with any production of syntax rule fixed-size-buffer-declarators
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_fixed_size_buffer_declarators_1:
						// emit syntax tree node associated with production
						// fixed-size-buffer-declarators: ','

						s += " " + node.m_comma.Emit (depth - 1);
						break;
					case production_kind.g_fixed_size_buffer_declarators_2:
						// emit syntax tree node associated with production
						// fixed-size-buffer-declarators: fixed-size-buffer-declarators fixed-size-buffer-declarator ',' Left

						s += " " + node.m_fixed_size_buffer_declarator.Emit (depth - 1);
						s += " " + node.m_comma.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule fixed-size-buffer-declarators
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "fixed_size_buffer_declarators (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_fixed_size_buffer_declarators_1:
						// emit syntax tree node associated with production
						// fixed-size-buffer-declarators: ','

						str += "comma";
						break;
					case production_kind.g_fixed_size_buffer_declarators_2:
						// emit syntax tree node associated with production
						// fixed-size-buffer-declarators: fixed-size-buffer-declarators fixed-size-buffer-declarator ',' Left

						str += ' ';
						str += node.m_fixed_size_buffer_declarator.EmitProductionTree (depth - 1);
						str += ' ';
						str += "comma";
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule fixed-size-buffer-declarators

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule fixed-size-buffer-declarators with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					fixed_size_buffer_declarators.production_kind kind = (fixed_size_buffer_declarators.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case fixed_size_buffer_declarators.production_kind.g_fixed_size_buffer_declarators_1:
							// traverse syntax tree node associated with production
							// fixed-size-buffer-declarators: ','

							node.m_comma.Visit (visitor, appData);
							break;
						case fixed_size_buffer_declarators.production_kind.g_fixed_size_buffer_declarators_2:
							// traverse syntax tree node associated with production
							// fixed-size-buffer-declarators: fixed-size-buffer-declarators fixed-size-buffer-declarator ',' Left

							node.m_fixed_size_buffer_declarator.Visit (visitor, appData);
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
			for (fixed_size_buffer_declarators node = this; node != null; node = node.m_fixed_size_buffer_declarators)
			{
				node.parent = parent;
				node.m_comma?.reparent (parent);
				node.m_fixed_size_buffer_declarator?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule fixed-size-buffer-declarators
		//

		public void _init ()
		{
			m_comma = null;
			m_fixed_size_buffer_declarators = null;
			m_fixed_size_buffer_declarator = null;
		}

		public delegate object IteratorDelegate (fixed_size_buffer_declarators p_fixed_size_buffer_declarators, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<fixed_size_buffer_declarators> stack = new Stack<fixed_size_buffer_declarators> ();
			fixed_size_buffer_declarators p_fixed_size_buffer_declarators;
			for (p_fixed_size_buffer_declarators = this; p_fixed_size_buffer_declarators != null; p_fixed_size_buffer_declarators = p_fixed_size_buffer_declarators.m_fixed_size_buffer_declarators)
				stack.Push (p_fixed_size_buffer_declarators);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule fixed-size-buffer-declarators

		// counter of all nodes associated with syntax rule fixed-size-buffer-declarators
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule fixed-size-buffer-declarators
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		[DataMember (Name = "m_fixed_size_buffer_declarators")] public fixed_size_buffer_declarators m_fixed_size_buffer_declarators { get; private set; }
		[DataMember (Name = "m_fixed_size_buffer_declarator")] public fixed_size_buffer_declarator m_fixed_size_buffer_declarator { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule fixed-size-buffer-declarators

		// delegate function (callback) prototype associated with syntax rule fixed-size-buffer-declarators
		public delegate bool fixed_size_buffer_declarators_Callback (SyntaxTreeCallbackReason reason, fixed_size_buffer_declarators.production_kind kind, fixed_size_buffer_declarators p_fixed_size_buffer_declarators);

		// event associated with syntax rule fixed-size-buffer-declarators
		public event fixed_size_buffer_declarators_Callback fixed_size_buffer_declarators_Event;

		// event trigger associated with syntax rule fixed-size-buffer-declarators
		public bool Raise_fixed_size_buffer_declarators_Event (SyntaxTreeCallbackReason reason, fixed_size_buffer_declarators.production_kind kind, fixed_size_buffer_declarators p_fixed_size_buffer_declarators)
		{
			bool? status = fixed_size_buffer_declarators_Event?.Invoke (reason, kind, p_fixed_size_buffer_declarators);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule fixed-size-buffer-declarators
		//
		// traverse syntax tree node associated with any production of syntax rule fixed-size-buffer-declarators
		//

		public void Traverse (fixed_size_buffer_declarators p_fixed_size_buffer_declarators)
		{
			if (p_fixed_size_buffer_declarators.isLocked())
				return;
			if (Raise_fixed_size_buffer_declarators_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (fixed_size_buffer_declarators.production_kind) p_fixed_size_buffer_declarators.kind, p_fixed_size_buffer_declarators))
				p_fixed_size_buffer_declarators.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					fixed_size_buffer_declarators.production_kind kind = (fixed_size_buffer_declarators.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_fixed_size_buffer_declarators_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case fixed_size_buffer_declarators.production_kind.g_fixed_size_buffer_declarators_1:
								// traverse syntax tree node associated with production
								// fixed-size-buffer-declarators: ','

							break;
							case fixed_size_buffer_declarators.production_kind.g_fixed_size_buffer_declarators_2:
								// traverse syntax tree node associated with production
								// fixed-size-buffer-declarators: fixed-size-buffer-declarators fixed-size-buffer-declarator ',' Left

								if (Raise_fixed_size_buffer_declarators_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_fixed_size_buffer_declarators_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_fixed_size_buffer_declarator);
								node.turn_inc ();
								Raise_fixed_size_buffer_declarators_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_fixed_size_buffer_declarators_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_fixed_size_buffer_declarators_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (fixed_size_buffer_declarators.production_kind) p_fixed_size_buffer_declarators.kind, p_fixed_size_buffer_declarators);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule fixed-size-buffer-declarators
		//

		public void TraverseCommon (fixed_size_buffer_declarators p_fixed_size_buffer_declarators)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_fixed_size_buffer_declarators.kind, p_fixed_size_buffer_declarators))
				p_fixed_size_buffer_declarators.Iterate (null, (node, appData) =>
				{
					fixed_size_buffer_declarators.production_kind kind = (fixed_size_buffer_declarators.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case fixed_size_buffer_declarators.production_kind.g_fixed_size_buffer_declarators_1:
							// traverse syntax tree node associated with production
							// fixed-size-buffer-declarators: ','

							TraverseCommon (node.m_comma);
							break;
						case fixed_size_buffer_declarators.production_kind.g_fixed_size_buffer_declarators_2:
							// traverse syntax tree node associated with production
							// fixed-size-buffer-declarators: fixed-size-buffer-declarators fixed-size-buffer-declarator ',' Left

							TraverseCommon (node.m_fixed_size_buffer_declarator);
							TraverseCommon (node.m_comma);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_fixed_size_buffer_declarators.kind, p_fixed_size_buffer_declarators);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule fixed-size-buffer-declarators

		//
		// create syntax tree node associated with production
		// fixed-size-buffer-declarators: ','

		//

		public fixed_size_buffer_declarators fixed_size_buffer_declarators_1 (SyntaxTreeToken p_token)
		{
			fixed_size_buffer_declarators p_fixed_size_buffer_declarators_ref = new fixed_size_buffer_declarators(p_token);
			p_token.parent = p_fixed_size_buffer_declarators_ref;
			Raise_fixed_size_buffer_declarators_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, fixed_size_buffer_declarators.production_kind.g_fixed_size_buffer_declarators_1, p_fixed_size_buffer_declarators_ref);
			return p_fixed_size_buffer_declarators_ref;
		}

		//
		// create syntax tree node associated with production
		// fixed-size-buffer-declarators: fixed-size-buffer-declarators fixed-size-buffer-declarator ',' Left

		//

		public fixed_size_buffer_declarators fixed_size_buffer_declarators_2 (fixed_size_buffer_declarators p_fixed_size_buffer_declarators, fixed_size_buffer_declarator p_fixed_size_buffer_declarator, SyntaxTreeToken p_token)
		{
			fixed_size_buffer_declarators p_fixed_size_buffer_declarators_ref = new fixed_size_buffer_declarators(p_fixed_size_buffer_declarators, p_fixed_size_buffer_declarator, p_token);
			p_fixed_size_buffer_declarators.parent = p_fixed_size_buffer_declarators_ref;
			p_fixed_size_buffer_declarator.parent = p_fixed_size_buffer_declarators_ref;
			p_token.parent = p_fixed_size_buffer_declarators_ref;
			Raise_fixed_size_buffer_declarators_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, fixed_size_buffer_declarators.production_kind.g_fixed_size_buffer_declarators_2, p_fixed_size_buffer_declarators_ref);
			return p_fixed_size_buffer_declarators_ref;
		}
		#endregion
	};
}
