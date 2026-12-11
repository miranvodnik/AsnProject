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
	// class associated with syntax rule qualified-identifier
	//

	[DataContract]
	public class	qualified_identifier : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule qualified-identifier
		public enum production_kind : ushort	// enumerated production(s) of syntax rule qualified-identifier
		{
			g_qualified_identifier_1 = 1,	// identifier

			g_qualified_identifier_2 = 2,	// qualified-identifier '.' identifier Left

		};
		#endregion
		#region production markers associated with the syntax rule qualified-identifier

		// markers associated with production: qualified-identifier -> identifier

		public enum production_marker_1 : ushort
		{
			m_identifier,
			final
		};

		// markers associated with production: qualified-identifier -> qualified-identifier '.' identifier Left

		public enum production_marker_2 : ushort
		{
			m_qualified_identifier,
			m_identifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule qualified-identifier

		// Constructor declaration(s) associated with production(s) of syntax rule qualified-identifier

		//
		// Constructor associated with the following production(s)
		// qualified-identifier -> identifier

		//

		public qualified_identifier (identifier p_identifier) : base ((uint) ProductionID._qualified_identifier_ID, (uint) production_kind.g_qualified_identifier_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_identifier = p_identifier;
		}

		//
		// Constructor associated with the following production(s)
		// qualified-identifier -> qualified-identifier '.' identifier Left

		//

		public qualified_identifier (qualified_identifier p_qualified_identifier, SyntaxTreeToken p_token, identifier p_identifier) : base ((uint) ProductionID._qualified_identifier_ID, (uint) production_kind.g_qualified_identifier_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_qualified_identifier = p_qualified_identifier;
			children[1] = m_dot = p_token;
			children[2] = m_identifier = p_identifier;
		}

		public qualified_identifier () { }

		// Copy constructor

		public qualified_identifier (qualified_identifier p_qualified_identifier) : base (p_qualified_identifier.id, p_qualified_identifier.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_qualified_identifier.appInfo;
			switch ((production_kind) p_qualified_identifier.kind)
			{
				case production_kind.g_qualified_identifier_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_identifier = (p_qualified_identifier.m_identifier != null) ? new identifier (p_qualified_identifier.m_identifier) : null) != null) m_identifier.parent = this;
					break;
				case production_kind.g_qualified_identifier_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_qualified_identifier = (p_qualified_identifier.m_qualified_identifier != null) ? new qualified_identifier (p_qualified_identifier.m_qualified_identifier) : null) != null) m_qualified_identifier.parent = this;
					if ((children [1] = m_dot = (p_qualified_identifier.m_dot != null) ? new SyntaxTreeToken (p_qualified_identifier.m_dot) : null) != null) m_dot.parent = this;
					if ((children [2] = m_identifier = (p_qualified_identifier.m_identifier != null) ? new identifier (p_qualified_identifier.m_identifier) : null) != null) m_identifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "qualified_identifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new qualified_identifier (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_identifier?.Dispose ();
				node.m_dot?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule qualified-identifier

		// Content changing function(s) associated with production(s) of syntax rule qualified-identifier

		//
		// Content changing function associated with following production(s)
		// qualified-identifier -> identifier

		//

		public void change(identifier p_identifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_qualified_identifier_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_identifier = p_identifier;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// qualified-identifier -> qualified-identifier '.' identifier Left

		//

		public void change(qualified_identifier p_qualified_identifier, SyntaxTreeToken p_token, identifier p_identifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_qualified_identifier_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_qualified_identifier = p_qualified_identifier;
			children [1] = m_dot = p_token;
			children [2] = m_identifier = p_identifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule qualified-identifier
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_identifier != null) && node.m_identifier.checkInclusion (element) ||
					(node.m_dot != null) && node.m_dot.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule qualified-identifier

		//
		// emit production tree node associated with any production of syntax rule qualified-identifier
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_qualified_identifier_1:
						// emit syntax tree node associated with production
						// qualified-identifier: identifier

						s += " " + node.m_identifier.Emit (depth - 1);
						break;
					case production_kind.g_qualified_identifier_2:
						// emit syntax tree node associated with production
						// qualified-identifier: qualified-identifier '.' identifier Left

						s += " " + node.m_dot.Emit (depth - 1);
						s += " " + node.m_identifier.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule qualified-identifier
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "qualified_identifier (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_qualified_identifier_1:
						// emit syntax tree node associated with production
						// qualified-identifier: identifier

						str += node.m_identifier.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_qualified_identifier_2:
						// emit syntax tree node associated with production
						// qualified-identifier: qualified-identifier '.' identifier Left

						str += ' ';
						str += "dot";
						str += ' ';
						str += node.m_identifier.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule qualified-identifier

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule qualified-identifier with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					qualified_identifier.production_kind kind = (qualified_identifier.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case qualified_identifier.production_kind.g_qualified_identifier_1:
							// traverse syntax tree node associated with production
							// qualified-identifier: identifier

							node.m_identifier.Visit (visitor, appData);
							break;
						case qualified_identifier.production_kind.g_qualified_identifier_2:
							// traverse syntax tree node associated with production
							// qualified-identifier: qualified-identifier '.' identifier Left

							node.m_dot.Visit (visitor, appData);
							node.m_identifier.Visit (visitor, appData);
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
			for (qualified_identifier node = this; node != null; node = node.m_qualified_identifier)
			{
				node.parent = parent;
				node.m_identifier?.reparent (parent);
				node.m_dot?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule qualified-identifier
		//

		public void _init ()
		{
			m_identifier = null;
			m_qualified_identifier = null;
			m_dot = null;
		}

		public delegate object IteratorDelegate (qualified_identifier p_qualified_identifier, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<qualified_identifier> stack = new Stack<qualified_identifier> ();
			qualified_identifier p_qualified_identifier;
			for (p_qualified_identifier = this; p_qualified_identifier != null; p_qualified_identifier = p_qualified_identifier.m_qualified_identifier)
				stack.Push (p_qualified_identifier);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule qualified-identifier

		// counter of all nodes associated with syntax rule qualified-identifier
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule qualified-identifier
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_qualified_identifier")] public qualified_identifier m_qualified_identifier { get; private set; }
		[DataMember (Name = "m_dot")] public SyntaxTreeToken m_dot { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule qualified-identifier

		// delegate function (callback) prototype associated with syntax rule qualified-identifier
		public delegate bool qualified_identifier_Callback (SyntaxTreeCallbackReason reason, qualified_identifier.production_kind kind, qualified_identifier p_qualified_identifier);

		// event associated with syntax rule qualified-identifier
		public event qualified_identifier_Callback qualified_identifier_Event;

		// event trigger associated with syntax rule qualified-identifier
		public bool Raise_qualified_identifier_Event (SyntaxTreeCallbackReason reason, qualified_identifier.production_kind kind, qualified_identifier p_qualified_identifier)
		{
			bool? status = qualified_identifier_Event?.Invoke (reason, kind, p_qualified_identifier);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule qualified-identifier
		//
		// traverse syntax tree node associated with any production of syntax rule qualified-identifier
		//

		public void Traverse (qualified_identifier p_qualified_identifier)
		{
			if (p_qualified_identifier.isLocked())
				return;
			if (Raise_qualified_identifier_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (qualified_identifier.production_kind) p_qualified_identifier.kind, p_qualified_identifier))
				p_qualified_identifier.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					qualified_identifier.production_kind kind = (qualified_identifier.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_qualified_identifier_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case qualified_identifier.production_kind.g_qualified_identifier_1:
								// traverse syntax tree node associated with production
								// qualified-identifier: identifier

								if (Raise_qualified_identifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_identifier);
								node.turn_inc ();
								Raise_qualified_identifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case qualified_identifier.production_kind.g_qualified_identifier_2:
								// traverse syntax tree node associated with production
								// qualified-identifier: qualified-identifier '.' identifier Left

								if (Raise_qualified_identifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_qualified_identifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_identifier);
								node.turn_inc ();
								Raise_qualified_identifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_qualified_identifier_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_qualified_identifier_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (qualified_identifier.production_kind) p_qualified_identifier.kind, p_qualified_identifier);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule qualified-identifier
		//

		public void TraverseCommon (qualified_identifier p_qualified_identifier)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_qualified_identifier.kind, p_qualified_identifier))
				p_qualified_identifier.Iterate (null, (node, appData) =>
				{
					qualified_identifier.production_kind kind = (qualified_identifier.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case qualified_identifier.production_kind.g_qualified_identifier_1:
							// traverse syntax tree node associated with production
							// qualified-identifier: identifier

							TraverseCommon (node.m_identifier);
							break;
						case qualified_identifier.production_kind.g_qualified_identifier_2:
							// traverse syntax tree node associated with production
							// qualified-identifier: qualified-identifier '.' identifier Left

							TraverseCommon (node.m_dot);
							TraverseCommon (node.m_identifier);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_qualified_identifier.kind, p_qualified_identifier);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule qualified-identifier

		//
		// create syntax tree node associated with production
		// qualified-identifier: identifier

		//

		public qualified_identifier qualified_identifier_1 (identifier p_identifier)
		{
			qualified_identifier p_qualified_identifier_ref = new qualified_identifier(p_identifier);
			p_identifier.parent = p_qualified_identifier_ref;
			Raise_qualified_identifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, qualified_identifier.production_kind.g_qualified_identifier_1, p_qualified_identifier_ref);
			return p_qualified_identifier_ref;
		}

		//
		// create syntax tree node associated with production
		// qualified-identifier: qualified-identifier '.' identifier Left

		//

		public qualified_identifier qualified_identifier_2 (qualified_identifier p_qualified_identifier, SyntaxTreeToken p_token, identifier p_identifier)
		{
			qualified_identifier p_qualified_identifier_ref = new qualified_identifier(p_qualified_identifier, p_token, p_identifier);
			p_qualified_identifier.parent = p_qualified_identifier_ref;
			p_token.parent = p_qualified_identifier_ref;
			p_identifier.parent = p_qualified_identifier_ref;
			Raise_qualified_identifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, qualified_identifier.production_kind.g_qualified_identifier_2, p_qualified_identifier_ref);
			return p_qualified_identifier_ref;
		}
		#endregion
	};
}
